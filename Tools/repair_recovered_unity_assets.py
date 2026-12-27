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

# Asset GUIDs embedded in the recovered Android build's URP Global Settings
# belong to its original package revision. Remap them to Unity 6000.3 / URP 17.3.
URP_RESOURCE_GUIDS = {
    "8ccab956af0bc9a41a83c15c938acdb6": "f6783ab646d374f94b199774402a5144",  # TerrainDetailLit
    "b613e088ae655e8448e062fdd17d30cf": "29868e73b638e48ca99a19ea58c48d90",  # WavingGrassBillboard
    "85c3af6fa93bb1e4597418397284d429": "e507fdfead5ca47e8b9a768b51c291a1",  # WavingGrass
    "a02b323b267d26a449ffb08d8a953e4f": "e6e9a19c3678ded42a3bc431ebef7dbd",  # FallbackError
    "31e4a143abd75e44f920c7cb23d2072f": "a89bee29cffa951418fc1e2da94d1959",  # BlitHDROverlay
    "1532593e82fa90e4399037d68dcd14de": "93446b5c5339d4f00b85c159e1159b7c",  # CoreBlit
    "2f7a50e27fba9f342822859283a8bea8": "d104b2fc1ca6445babb8e90b0758136b",  # CoreBlitColorAndDepth
    "baf6a97b4f49690408febdf4072d81f4": "04c410c9937594faa893a11dceb85f7e",  # Sampling
    "798af37e458cf534a9c27eb70578c0b0": "e3d24661c1e055f45a7560c033dbb837",  # BlueNoise64
    "c4224c569a228f4408393e9cb501a49a": "f9ee4ed84c1d10c49aabb9b210b0fc44",  # BayerMatrix
    "ebf0761138bab154399fa36191e0f34d": "26a413214480ef144b2915d6ff4d0beb",  # DebugFont
    "499d92bda11381a4f9d02935ac6b22c5": "cf852408f2e174538bcd9b7fda1c5ae7",  # DebugReplacement
    "282ebdca69834914bae776556856b2db": "573620ae32aec764abd4d728906d2587",  # HDRDebugView
    "2ec07c02f5738d344bd40bc9c28d2ace": "53626a513ea68ce47b59dc1299fe3959",  # ProbeVolumeSamplingDebug
    "ed41c670a7ff7c147a23b9419421032b": "0849e84e3d62649e8882e9d6f056a017",  # SSAO shader
    "c7a66e1cf1ece4545a20dfaec222e117": "4431b1f1f743fbf4eb310a967890cbea",  # XROcclusionMesh
    "e3dfef8e9ce5b7549858ceebe0889b57": "d5a307c014552314b9f560906d708772",  # XRMirrorView
    "b8f57fd64a7e64c4381e5116e34380fe": "f89aac1e4f84468418fe30e611dff395",  # XRMotionVector
    "758c1b3d867f21f428be4b8fe6f57650": "d6dae50ee9e1bfa4db75f19f99355220",  # CopyDepth
    "6c6f96d2181c61e4fa1b35bec2b09ed2": "c56b7e0d4c7cb484e959caeeedae9bbf",  # CameraMotionVectors
    "4bbf91b2c060a444aa0f2b5d78273eee": "e9155b26e1bc55942a41e518703fe304",  # StencilDeferred
    "631018986cb03eb47aae74178951e898": "222cce62363a44a380c36bf03b392608",  # ClusterDeferred
    "0f64aaf810ae9864fbbfb1fe60ce3367": "8c3ee818f2efa514c889881ccb2e95a2",  # StencilDitherMaskSeed
    "44d026d2ea448874bb0af26871b42b1e": "f056d8bd2a1c7e44e9729144b4c70395",  # DBufferClear
    "92613ae521faf9c4c92d260bf0593ebd": "36f118343fc974119bee3d09e2111500",  # SSAO BlueNoise 0
    "9acc195243247af42bdf5e83f5748c8c": "4b7b083e6b6734e8bb2838b0b50a0bc8",  # SSAO BlueNoise 1
    "850242e2bd26eb742b47b19f15708d32": "c06cc21c692f94f5fb5206247191eeee",  # SSAO BlueNoise 2
    "a8a5819410f22a047b73e79c9a4687d1": "cb76dd40fa7654f9587f6a344f125c9a",  # SSAO BlueNoise 3
    "493efb6836edc2d409554748108c5364": "e32226222ff144b24bf3a5a451de54bc",  # SSAO BlueNoise 4
    "efaa1cf256629464bbc340b3970cdf7f": "3302065f671a8450b82c9ddf07426f3a",  # SSAO BlueNoise 5
    "c73c584b1553e1a4aad24f2c0b6d9e33": "56a77a3e8d64f47b6afe9e3c95cb57d5",  # SSAO BlueNoise 6
    "d7a70959f4e03dd4799de210c9f0202b": "cacb30de6c40c7444bbc78cb0a81fd2a",  # VRS texture compute
    "10c9905b7ed25b845baf208172161dec": "620b55b8040a88d468e94abe55bed5ba",  # VRS visualization
    "b9c4e5ef42d40b6408b7ed005e7bdb75": "12dc59547ea167a4ab435097dd0f9add",  # CoreCopy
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
resource_guid_repairs = 0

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
        lambda m: m.group(1) + "11500000" + m.group(2) + CURRENT_VOLUME_COMPONENT_GUID + m.group(3),
        updated,
    )
    updated, profile_count = volume_profile_pattern.subn(
        lambda m: m.group(1) + CURRENT_VOLUME_PROFILE_GUID + m.group(2), updated
    )
    for old_guid, new_guid in URP_RESOURCE_GUIDS.items():
        updated, resource_count = re.subn(
            r"(?i)(guid:\\s*)" + old_guid + r"(?=\\s*,)",
            lambda match, guid=new_guid: match.group(1) + guid,
            updated,
        )
        resource_guid_repairs += resource_count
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
print(f"Grind Fog shader references repaired: {shader_repairs}")
print(f"URP resource GUID references repaired: {resource_guid_repairs}")
print(f"Changed files: {len(set(changed_files))}")
if unknown:
    print("Unmapped legacy MonoScript fileIDs (left untouched):")
    for file_id, paths in sorted(unknown.items(), key=lambda item: int(item[0])):
        print(f"  {file_id}: {len(paths)} occurrence(s); examples: {', '.join(paths[:4])}")
else:
    print("No unmapped references to the legacy URP MonoScript GUID remain.")
