#!/usr/bin/env python3
"""Repair AssetRipper's recovered URP MonoScript references before Unity imports the project."""
from collections import Counter, defaultdict
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "Assets"
LEGACY_URP_GUID = "c88ab7b37c4f350242674d2efd621c19"
LEGACY_VOLUME_PROFILE_GUID = "57c9a3e5193e26c4b968cc86e528416d"
CURRENT_VOLUME_PROFILE_GUID = "d7fd9488000d3734a9e00ee676215985"
LEGACY_VOLUME_COMPONENT_FILE_ID = "1520420858"
CURRENT_VOLUME_COMPONENT_GUID = "172515602e62fb746b5d573b38a5fe58"
BROKEN_GRIND_FOG_SHADER_GUID = "a6f7844f9ec79614b95322826882c681"
GRIND_FOG_SHADER_GUID = "38449af477a45394792aed80de83000c"

# GUIDs from Unity Graphics 6000.3 / URP 17.3 package metadata.
URP_SCRIPT_GUIDS = {
    "-549186028": "bf2edee5c58d82540a51f03df9d42094",  # UniversalRenderPipelineAsset
    "-1575395517": "de640fe3d0db1804a85f9fc8f5cadab6",  # UniversalRendererData
    "304953222": "572910c10080c0945a0ef731ccedc739",  # PostProcessData
    "2046858975": "f62c9c65cf3354c93be831c8bc075510",  # ScreenSpaceAmbientOcclusion
    "421016351": "06437c1ff663d574d9447842ba0a72e4",  # ScreenSpaceLensFlare
    "474283971": "2ec995e51a6e251468d2a3fd8a686257",  # UniversalRenderPipelineGlobalSettings
    "464656391": "0b2db86121404754db890f4c8dfe81b2",  # Bloom
    "-1728269046": "66f335fb1ffd8684294ad653bf1c7564",  # ColorAdjustments
    "938447500": "a79441f348de89743a2939f4d699eac1",  # UniversalAdditionalCameraData
    "-1431003440": "474bcb49853aa07438625e644c072ee6",  # UniversalAdditionalLightData
    "250344640": "d7fd9488000d3734a9e00ee676215985",  # VolumeProfile
    "-1142122322": "cdfbdbb87d3286943a057f7791b43141",  # ChannelMixer
    "456897975": "81180773991d8724ab7f2d216912b564",  # ChromaticAberration
    "1948069495": "3eb4b772797da9440885e8bd939e9560",  # ColorCurves
    "257616187": "e021b4c809a781e468c2988c016ebbea",  # ColorLookup
    "-2085558323": "c01700fd266d6914ababb731e09af2eb",  # DepthOfField
    "-534242816": "29fa0085f50d5e54f8144f766051a691",  # FilmGrain
    "-1562019045": "c5e1dc532bcb41949b58bc4f2abfbb7e",  # LensDistortion
    "282247082": "5485954d14dfb9a4c8ead8edb0ded5b1",  # LiftGammaGain
    "224828655": "ccf1aba9553839d41ae37dd52e9ebcce",  # MotionBlur
    "-1302714509": "fb60a22f311433c4c962b888d1393f88",  # PaniniProjection
    "815276277": "558a8e2b6826cf840aae193990ba9f2e",  # ShadowsMidtonesHighlights
    "-1771661620": "70afe9e12c7a7ed47911bb608a23a8ff",  # SplitToning
    "640956576": "97c23e3b12dc18c42a140437e53d3951",  # Tonemapping
    "565963466": "899c54efeace73346a0a16faa3afe726",  # Vignette
    "-1094021734": "221518ef91623a7438a71fef23660601",  # WhiteBalance
}

TEXT_EXTENSIONS = {
    ".asset", ".unity", ".prefab", ".mat", ".controller",
    ".overridecontroller", ".anim", ".mixer", ".playable",
}

script_pattern = re.compile(
    rf"(m_Script:\s*\{{fileID:\s*)(-?\d+)(,\s*guid:\s*)"
    + LEGACY_URP_GUID
    + r"(,\s*type:\s*3\s*\})"
)
# AssetRipper reused the legacy VolumeProfile script GUID for the Volume component;
# the fileID distinguishes Volume (1520420858) from VolumeProfile (250344640).
volume_component_pattern = re.compile(
    r"(m_Script:\s*\{fileID:\s*)" + LEGACY_VOLUME_COMPONENT_FILE_ID
    + r"(,\s*guid:\s*)" + LEGACY_VOLUME_PROFILE_GUID
    + r"(,\s*type:\s*3\s*\})"
)
volume_profile_pattern = re.compile(
    r"(m_Script:\s*\{fileID:\s*250344640,\s*guid:\s*)"
    + LEGACY_VOLUME_PROFILE_GUID
    + r"(,\s*type:\s*3\s*\})"
)
shader_pattern = re.compile(
    r"(m_Shader:\s*\{fileID:\s*4800000,\s*guid:\s*)"
    + BROKEN_GRIND_FOG_SHADER_GUID
    + r"(,\s*type:\s*3\s*\})"
)

repaired = Counter()
unknown = defaultdict(list)
changed_files = []
volume_profile_repairs = 0
volume_component_repairs = 0
shader_repairs = 0

for path in ASSETS.rglob("*"):
    if not path.is_file() or path.suffix.lower() not in TEXT_EXTENSIONS:
        continue
    try:
        original = path.read_text(encoding="utf-8")
    except (UnicodeDecodeError, OSError):
        continue

    def replace_legacy_script(match):
        file_id = match.group(2)
        new_guid = URP_SCRIPT_GUIDS.get(file_id)
        if new_guid is None:
            unknown[file_id].append(str(path.relative_to(ROOT)))
            return match.group(0)
        repaired[file_id] += 1
        return match.group(1) + "11500000" + match.group(3) + new_guid + match.group(4)

    updated = script_pattern.sub(replace_legacy_script, original)
    updated, component_count = volume_component_pattern.subn(
        lambda m: m.group(1) + "11500000" + m.group(3) + CURRENT_VOLUME_COMPONENT_GUID + m.group(4),
        updated,
    )
    updated, profile_count = volume_profile_pattern.subn(
        lambda m: m.group(1) + CURRENT_VOLUME_PROFILE_GUID + m.group(2), updated
    )
    updated, shader_count = shader_pattern.subn(
        lambda m: m.group(1) + GRIND_FOG_SHADER_GUID + m.group(2), updated
    )
    volume_profile_repairs += profile_count
    volume_component_repairs += component_count
    shader_repairs += shader_count

    if updated != original:
        path.write_text(updated, encoding="utf-8", newline="")
        changed_files.append(str(path.relative_to(ROOT)))

# Restore the global settings asset if a previous recovery attempt removed it.
global_asset = ASSETS / "MonoBehaviour" / "UniversalRenderPipelineGlobalSettings.asset"
backup = ROOT / "Recovery" / "UniversalRenderPipelineGlobalSettings.asset.backup.txt"
if not global_asset.exists() and backup.exists():
    global_asset.write_text(backup.read_text(encoding="utf-8"), encoding="utf-8", newline="")
    changed_files.append(str(global_asset.relative_to(ROOT)))

global_meta = Path(str(global_asset) + ".meta")
if global_asset.exists():
    meta_text = (
        "fileFormatVersion: 2\n"
        "guid: d20bdcc831f763942a2b922bf7db9166\n"
        "timeCreated: 1798255430\n"
        "licenseType: Free\n"
        "NativeFormatImporter:\n"
        "  externalObjects: {}\n"
        "  mainObjectFileID: 11400000\n"
        "  userData:\n"
        "  assetBundleName:\n"
        "  assetBundleVariant:\n"
    )
    if not global_meta.exists() or global_meta.read_text(encoding="utf-8") != meta_text:
        global_meta.write_text(meta_text, encoding="utf-8", newline="")
        changed_files.append(str(global_meta.relative_to(ROOT)))

graphics_settings = ROOT / "ProjectSettings" / "GraphicsSettings.asset"
if graphics_settings.exists():
    content = graphics_settings.read_text(encoding="utf-8")
    map_block = (
        "  m_RenderPipelineGlobalSettingsMap:\n"
        "    UnityEngine.Rendering.Universal.UniversalRenderPipeline: "
        "{fileID: 11400000, guid: d20bdcc831f763942a2b922bf7db9166, type: 2}"
    )
    updated, count = re.subn(
        r"(?m)^  m_RenderPipelineGlobalSettingsMap:.*$", map_block, content, count=1
    )
    if not count:
        updated, count = re.subn(
            r"(?m)^(  m_CustomRenderPipeline:.*)$",
            lambda m: m.group(1) + "\n" + map_block,
            content,
            count=1,
        )
    if count and updated != content:
        graphics_settings.write_text(updated, encoding="utf-8", newline="")
        changed_files.append(str(graphics_settings.relative_to(ROOT)))
    elif not count:
        print("WARNING: Could not locate the GraphicsSettings render-pipeline registration point.")

print(f"URP script references repaired: {sum(repaired.values())}")
for file_id, count in sorted(repaired.items(), key=lambda item: int(item[0])):
    print(f"  fileID {file_id}: {count}")
print(f"Legacy VolumeProfile references repaired: {volume_profile_repairs}")
print(f"Legacy Volume component references repaired: {volume_component_repairs}")
print(f"Legacy Volume component references repaired: {volume_component_repairs}")
print(f"Grind Fog shader references repaired: {shader_repairs}")
print(f"Changed files: {len(set(changed_files))}")
if unknown:
    print("Unmapped legacy MonoScript fileIDs (left untouched):")
    for file_id, paths in sorted(unknown.items(), key=lambda item: int(item[0])):
        print(f"  {file_id}: {len(paths)} occurrence(s); examples: {', '.join(paths[:4])}")
else:
    print("No unmapped references to the legacy URP MonoScript GUID remain.")
