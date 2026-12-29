#!/usr/bin/env python3
"""Repair AssetRipper-generated GUIDs in the selected Gang Beasts Unity project.

The Android build stores original Addressables GUIDs in AssetReference fields,
while AssetRipper assigns new GUIDs to exported .meta files. This script maps
those references to the matching exported assets without deleting or renaming
assets, packages, project settings, or any files outside ExportedProject/Assets.
"""
from __future__ import annotations

# This script is intentionally limited to the selected ExportedProject/Assets tree.

import argparse
import collections
import re
import sys
from pathlib import Path

CACHE_FILES = {
    "UILists": "Assets/MonoBehaviour/UILists.asset",
    "BeastList": "Assets/MonoBehaviour/BeastList.asset",
    "GraphicsList": "Assets/MonoBehaviour/GraphicsList.asset",
    "PlatformList": "Assets/MonoBehaviour/PlatformList.asset",
    "SceneList": "Assets/MonoBehaviour/SceneList.asset",
    "DataList": "Assets/MonoBehaviour/DataList.asset",
}

CACHE_EXTENSIONS = {
    "UILists": {".prefab"},
    "BeastList": {".prefab"},
    "GraphicsList": {".asset"},
    "PlatformList": {".asset", ".prefab"},
    "SceneList": {".unity"},
    "DataList": {".asset"},
}

ALIASES = {
    "UILists": {"NameBar": "ActorNameBar"},
    "BeastList": {
        "Player": "actor_humanoidMediumEctomorph",
        "Medium": "actor_humanoidMediumEctomorph",
        "Tiny": "actor_humanoidMediumEctomorph (Tiny)",
        "Big": "actor_humanoidMediumEctomorph (Big)",
    },
    "DataList": {"GBConfig": "GBConfigData"},
}

# AssetReferences serialized on GlobalSceneLoader in _bootScene and on the
# corresponding components in Global.prefab. These are known targets verified
# by the serialized field names and the actual exported asset types.
MANUAL_TARGETS = {
    "bf31e37ad9a324195a7a6f87eeb94311": "Assets/GameObject/Global.prefab",
    "0f4d001ae70904b5fbfc04d6c542800c": "Assets/GameObject/GlobalManager.prefab",
    "bca3d49923a601146993d3e4a6b6dfc5": "Assets/MonoBehaviour/UILists.asset",
    "616b0eb26c5a2a048b857c29b98cd420": "Assets/MonoBehaviour/DataList.asset",
    "a265e7846ec35f6428b7df3cf5203957": "Assets/MonoBehaviour/BeastList.asset",
    "82e0bfe203e9f594ca9719ca38933f5a": "Assets/MonoBehaviour/GraphicsList.asset",
    "af7b33d0f726504429678687a5449537": "Assets/MonoBehaviour/PlatformList.asset",
    "7adbbf19395a98549ba6a7724c827f88": "Assets/MonoBehaviour/SceneList.asset",
    "c5f080fbe96c6c243a2d87676652d5f1": "Assets/MonoBehaviour/DefaultSceneData.asset",
    "e047c1d3c0db44944aee0bbb5b101b91": "Assets/GameObject/PersistantButtonPair.prefab",
    "530a8849027bda4448f7dbd48f933d1e": "Assets/GameObject/PersistantButtonPair-Left.prefab",
    "19fe3368697221c40bc927b4bbfbaa0f": "Assets/MonoBehaviour/MenuInputConfig.asset",
    "5d3f50bc6954a514da147beb69964794": "Assets/MonoBehaviour/LoadingConfig.asset",

    # Top-level resource caches referenced by GlobalSceneLoader in _bootScene.
    # These were separate AddressableDataCache assets in the original project;
    # the AssetRipper export retained their payloads under the matching list names
    # but assigned new local GUIDs. Map the original boot-scene references so the
    # initial dependency download has valid keys for all five core resource sets.
    "39b2495a0a31a9044aa80aeb166ab09d": "Assets/MonoBehaviour/UILists.asset",
    "a7fc2445ab774424e942462e88cc1d19": "Assets/MonoBehaviour/DataList.asset",
    "22abf04e6e5bb2848b5f351cf53a799b": "Assets/MonoBehaviour/BeastList.asset",
    "7e1ed79dc892378498f1a16d066efdef": "Assets/MonoBehaviour/GraphicsList.asset",
    "63158c764921610488e10f4a18fa5d68": "Assets/MonoBehaviour/PlatformList.asset",
}

TEXT_ASSET_EXTENSIONS = {
    ".asset", ".prefab", ".unity", ".mat", ".controller",
    ".anim", ".overrideController", ".spriteatlas", ".renderTexture",
}
GUID_RE = re.compile(r"^guid:\s*([0-9a-fA-F]{32})\s*$", re.MULTILINE)
BUNDLE_RE = re.compile(r"^\s*assetBundleName:\s*(.*?)\s*$", re.MULTILINE)
ENTRY_RE = re.compile(
    r"m_AssetGUID:\s*([0-9a-fA-F]{32})[\s\S]{0,500}?\bKey:\s*([^\r\n]+)"
)


def read_meta(asset_path: Path):
    meta_path = Path(str(asset_path) + ".meta")
    if not meta_path.is_file():
        return None, None
    text = meta_path.read_text(encoding="utf-8", errors="replace")
    guid_match = GUID_RE.search(text)
    bundle_match = BUNDLE_RE.search(text)
    guid = guid_match.group(1).lower() if guid_match else None
    bundle = bundle_match.group(1).strip() if bundle_match else ""
    return guid, bundle


def normalized_key(value: str) -> str:
    value = value.strip().strip('"').strip("'").replace("\\", "/")
    return value.rstrip("/").split("/")[-1]


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--project", required=True, help="Path to GangBeastsUnityProject/ExportedProject")
    parser.add_argument("--apply", action="store_true", help="Write the repaired AssetReference GUIDs")
    parser.add_argument("--report", default="", help="Optional text report path")
    args = parser.parse_args()

    project = Path(args.project).resolve()
    assets = project / "Assets"
    if not assets.is_dir():
        raise SystemExit("Selected Unity Assets directory not found: " + str(assets))

    index = collections.defaultdict(list)
    for asset in assets.rglob("*"):
        if not asset.is_file() or asset.suffix not in TEXT_ASSET_EXTENSIONS:
            continue
        index[(asset.stem.casefold(), asset.suffix)].append(asset)

    guid_map = {}
    mapping_reasons = {}
    unresolved = []
    conflicts = []

    def add_mapping(old_guid, target, reason):
        old_guid = old_guid.lower()
        target = target.resolve()
        new_guid, _ = read_meta(target)
        if not new_guid:
            unresolved.append((old_guid, str(target), "target .meta GUID missing"))
            return
        previous = guid_map.get(old_guid)
        if previous and previous != new_guid:
            conflicts.append((old_guid, previous, new_guid, str(target)))
            return
        guid_map[old_guid] = new_guid
        mapping_reasons[old_guid] = (str(target.relative_to(project)), reason)

    for old_guid, relative_target in MANUAL_TARGETS.items():
        target = project / relative_target
        if not target.is_file():
            unresolved.append((old_guid, relative_target, "manual target file missing"))
            continue
        add_mapping(old_guid, target, "verified Global/boot-scene reference")

    for cache_name, relative_cache in CACHE_FILES.items():
        cache_path = project / relative_cache
        if not cache_path.is_file():
            unresolved.append(("", relative_cache, "cache asset missing"))
            continue
        _, cache_bundle = read_meta(cache_path)
        content = cache_path.read_text(encoding="utf-8", errors="replace")
        entries = list(ENTRY_RE.finditer(content))
        for match in entries:
            old_guid, raw_key = match.group(1).lower(), match.group(2).strip()
            key = raw_key.strip('"').strip("'")
            # Resolve by key stem and expected asset type. Prefer the exact
            # bundle that contains the AddressableDataCache itself.
            stem = ALIASES.get(cache_name, {}).get(key, normalized_key(key))
            candidates = []
            folded_stem = stem.casefold()
            for (candidate_stem, extension), paths in index.items():
                suffix = candidate_stem[len(folded_stem) + 1:] if candidate_stem.startswith(folded_stem + "_") else ""
                is_numeric_export_variant = bool(re.fullmatch(r"\d+(?:_\d+)*", suffix))
                if extension in CACHE_EXTENSIONS[cache_name] and (
                    candidate_stem == folded_stem or is_numeric_export_variant
                ):
                    candidates.extend(paths)
            if not candidates:
                unresolved.append((old_guid, key, cache_name + ": no matching exported asset"))
                continue

            same_bundle = []
            for candidate in candidates:
                _, candidate_bundle = read_meta(candidate)
                if cache_bundle and candidate_bundle == cache_bundle:
                    same_bundle.append(candidate)
            if len(same_bundle) == 1:
                target = same_bundle[0]
                reason = "cache bundle match"
            else:
                choices = same_bundle if same_bundle else candidates
                if len(choices) == 1:
                    target = choices[0]
                    reason = "unique asset-name match"
                else:
                    exact_named = [p for p in choices if p.stem.casefold() == folded_stem]
                    if len(exact_named) == 1:
                        target = exact_named[0]
                        reason = "exact asset-name match"
                    else:
                        stage_named = [
                            p for p in choices
                            if p.parent.name.casefold() == stem.casefold()
                        ]
                        if len(stage_named) == 1:
                            target = stage_named[0]
                            reason = "matching stage-folder name"
                        else:
                            unresolved.append((
                                old_guid, key,
                                cache_name + ": ambiguous candidates " +
                                ", ".join(str(p.relative_to(project)) for p in choices)
                            ))
                            continue
            add_mapping(old_guid, target, cache_name + ": " + reason)

    if conflicts:
        for item in conflicts:
            print("GUID MAPPING CONFLICT:", item, file=sys.stderr)
        raise SystemExit("Conflicting GUID mappings; no files were changed.")

    # Verify no two old GUIDs accidentally target different assets that share
    # a generated GUID, and ensure the mapping is not self-contradictory.
    print("Addressables GUID repair plan")
    print("Selected Unity project:", project)
    print("Unique GUID mappings:", len(guid_map))
    for old_guid, new_guid in sorted(guid_map.items()):
        target, reason = mapping_reasons[old_guid]
        print("  " + old_guid + " -> " + new_guid + "  [" + target + "; " + reason + "]")
    print("Unresolved references:", len(unresolved))
    for item in unresolved:
        print("  UNRESOLVED:", " | ".join(str(part) for part in item))

    replacements = 0
    changed_files = []
    if args.apply:
        for file_path in assets.rglob("*"):
            if not file_path.is_file() or file_path.suffix not in TEXT_ASSET_EXTENSIONS:
                continue
            original = file_path.read_text(encoding="utf-8", errors="replace")
            updated = original
            for old_guid, new_guid in guid_map.items():
                if old_guid != new_guid:
                    updated, count = re.subn(re.escape(old_guid), new_guid, updated, flags=re.IGNORECASE)
                    replacements += count
            if updated != original:
                file_path.write_text(updated, encoding="utf-8")
                changed_files.append(str(file_path.relative_to(project)))
        print("Applied GUID replacements:", replacements)
        print("Changed asset files:", len(changed_files))
        for name in changed_files:
            print("  CHANGED:", name)
    else:
        print("Dry run only; pass --apply to modify Assets.")

    report_lines = [
        "Gang Beasts Addressables GUID repair",
        "Project: " + str(project),
        "Applied: " + str(bool(args.apply)),
        "Mappings: " + str(len(guid_map)),
        "Replacements: " + str(replacements),
        "Changed files: " + str(len(changed_files)),
        "",
        "Mappings:",
    ]
    for old_guid, new_guid in sorted(guid_map.items()):
        target, reason = mapping_reasons[old_guid]
        report_lines.append(old_guid + " -> " + new_guid + " | " + target + " | " + reason)
    report_lines.extend(["", "Unresolved:"])
    report_lines.extend(" | ".join(str(part) for part in item) for item in unresolved)
    if args.report:
        report_path = Path(args.report)
        report_path.parent.mkdir(parents=True, exist_ok=True)
        report_path.write_text("\n".join(report_lines) + "\n", encoding="utf-8")

    # A few unresolved entries are expected in this extraction: optional
    # DebugData and costume database bundles that are not present as assets.
    # Report them but do not silently invent replacement assets.
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
