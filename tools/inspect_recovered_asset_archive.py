#!/usr/bin/env python3
"""Inspect the repository's recovered Gang Beasts asset archive without extracting the whole archive."""
from __future__ import annotations

import argparse
import json
import re
import zipfile
from pathlib import Path

GUID_RE = re.compile(r"(?im)^guid:\s*([0-9a-f]{32})\s*$")
GUID_ANY_RE = re.compile(r"(?i)(?:m_AssetGUID:\s*|guid:\s*)([0-9a-f]{32})")
TARGET_GUIDS = {
    "b0af1bb3a22f51041b55e6db1e003c85": "DefaultSceneData.WavesData",
    "2221dbd97de89d741b10eb57f5b1d293": "DefaultSceneData.RumbleData",
    "78d7902e6e1451f4cb094fb48dac3974": "DefaultSceneData.FootballData",
    "7b85c7427a40d09489a5a5b99d83c1b2": "DefaultSceneData.CaptureTheFlagData",
    "c76eca0a6b6ce9b4c941f8c1eab060d0": "DefaultSceneData.KingOfTheHillData",
    "f41f570f9ca3d8844bb18d1410b66402": "DataList.GameModeSetupConfiguration",
    "747230436847b7a47bd58e7d74613e7d": "DataList.GBConfig",
    "77902706780ff4343b6cc65059ff138a": "DataList.CostumeDatabase",
    "71e760a77f112e74ba58bcfb623664c0": "DataList.CostumeBundleDatabase",
    "789b9cd020ed5ff45ac19b56948a349b": "DefaultSceneData.SpawnList",
}
TEXT_SUFFIXES = {".asset", ".meta", ".prefab", ".unity", ".mat", ".controller", ".anim", ".json", ".yaml", ".yml", ".txt"}
NAME_RE = re.compile(r"(wavedata|rumbledata|footballdata|capturetheflagdata|kingofthehilldata|spawnlist|scenedata|costumepresetdatabase|costumedatabase|costumebundledatabase|gamemodesetupconfiguration|gbconfig)", re.I)
SCRIPTABLE_CLASSES = {
    "SceneData", "SpawnList", "WavesData", "RumbleData", "FootballData",
    "CaptureTheFlagData", "KingOfTheHillData", "SpawnPatternCarrier",
    "SceneAudioConfig", "CostumeDatabase", "CostumeBundleDatabase",
    "CostumePresetDatabase", "GameModeSetupConfiguration", "GBConfig",
    "DataList", "BeastList", "SceneList",
}
SCRIPT_GUID_RE = re.compile(r"(?im)m_Script:\s*\{fileID:\s*11500000,\s*guid:\s*([0-9a-f]{32})")

def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--archive", required=True)
    ap.add_argument("--output", required=True)
    args = ap.parse_args()
    out = Path(args.output)
    selected = out / "selected"
    selected.mkdir(parents=True, exist_ok=True)

    with zipfile.ZipFile(args.archive) as zf:
        infos = [i for i in zf.infolist() if not i.is_dir()]
        by_name = {i.filename: i for i in infos}
        guid_to_meta = {}
        text_hits = []
        named_hits = []
        guid_hits = {g: [] for g in TARGET_GUIDS}
        total_uncompressed = sum(i.file_size for i in infos)
        script_guid_to_class = {}
        for info in infos:
            if not info.filename.lower().endswith(".cs.meta"):
                continue
            class_name = Path(info.filename[:-9]).name
            if class_name not in SCRIPTABLE_CLASSES:
                continue
            try:
                meta_text = zf.read(info).decode("utf-8", errors="ignore")
            except Exception:
                continue
            meta_match = GUID_RE.search(meta_text)
            if meta_match:
                script_guid_to_class[meta_match.group(1).lower()] = class_name

        scriptable_object_candidates = []

        for info in infos:
            lower = info.filename.lower()
            basename = Path(lower).name
            if NAME_RE.search(basename):
                named_hits.append({"path": info.filename, "size": info.file_size})
            if Path(lower).suffix not in TEXT_SUFFIXES or info.file_size > 12 * 1024 * 1024:
                continue
            try:
                raw = zf.read(info)
                text = raw.decode("utf-8", errors="ignore")
            except Exception:
                continue
            if lower.endswith(".meta"):
                m = GUID_RE.search(text)
                if m:
                    guid_to_meta[m.group(1).lower()] = info.filename
            script_match = SCRIPT_GUID_RE.search(text)
            if script_match:
                class_name = script_guid_to_class.get(script_match.group(1).lower())
                if class_name:
                    scriptable_object_candidates.append({"path": info.filename, "class": class_name, "size": info.file_size})
                    selected_paths.add(info.filename)
                    if info.filename + ".meta" in by_name:
                        selected_paths.add(info.filename + ".meta")
            found = {m.group(1).lower() for m in GUID_ANY_RE.finditer(text)}
            matched = sorted(found.intersection(TARGET_GUIDS))
            if matched:
                text_hits.append({"path": info.filename, "guids": matched, "size": info.file_size})
                for guid in matched:
                    guid_hits[guid].append(info.filename)

        selected_paths = set()
        folder_tokens = (
            "/Assets/MonoBehaviour/",
            "/Assets/Costumes/BundleAssets/ScriptableObjects/",
            "/Assets/Costumes/BundleAssets/Materials/",
            "/Assets/AddressableAssetsData/",
        )
        folder_suffixes = {".asset", ".meta", ".mat", ".json", ".txt", ".yaml", ".yml"}
        for info in infos:
            normalized = "/" + info.filename.replace("\\", "/")
            if any(token in normalized for token in folder_tokens):
                if Path(info.filename.lower()).suffix in folder_suffixes:
                    selected_paths.add(info.filename)
                    if not info.filename.lower().endswith(".meta") and info.filename + ".meta" in by_name:
                        selected_paths.add(info.filename + ".meta")
            if info.filename.lower().endswith("/projectsettings/projectversion.txt"):
                selected_paths.add(info.filename)
        for guid, meta_path in guid_to_meta.items():
            if guid in TARGET_GUIDS:
                selected_paths.add(meta_path)
                asset_path = meta_path[:-5] if meta_path.endswith(".meta") else ""
                if asset_path in by_name:
                    selected_paths.add(asset_path)
        for info in infos:
            if NAME_RE.search(Path(info.filename.lower()).name):
                selected_paths.add(info.filename)
        for hit in text_hits:
            selected_paths.add(hit["path"])

        extracted = []
        for path in sorted(selected_paths):
            if path not in by_name:
                continue
            target = selected / path
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(zf.read(by_name[path]))
            extracted.append({"path": path, "size": by_name[path].file_size})

        report = {
            "archive": str(args.archive),
            "entry_count": len(infos),
            "uncompressed_bytes": total_uncompressed,
            "guid_to_meta": {g: guid_to_meta.get(g) for g in TARGET_GUIDS},
            "guid_references": {g: {"meaning": meaning, "found_in": guid_hits[g]} for g, meaning in TARGET_GUIDS.items()},
            "named_asset_candidates": named_hits,
            "scriptable_object_candidates": scriptable_object_candidates,
            "text_reference_hits": text_hits,
            "selected_files": extracted,
        }
        (out / "inspection.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
        (out / "inspection.txt").write_text(
            "Archive entries: %d\nUncompressed bytes: %d\nSelected files: %d\n\n" %
            (len(infos), total_uncompressed, len(extracted)) +
            "\n".join("%s -> %s" % (g, guid_to_meta.get(g, "NOT FOUND")) for g in TARGET_GUIDS),
            encoding="utf-8",
        )
        print(json.dumps({
            "entry_count": len(infos),
            "uncompressed_bytes": total_uncompressed,
            "selected_count": len(extracted),
            "guid_to_meta": report["guid_to_meta"],
            "named_asset_candidates": named_hits[:80],
            "scriptable_object_candidates": scriptable_object_candidates[:120],
        }, indent=2))
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
