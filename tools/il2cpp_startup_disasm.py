#!/usr/bin/env python3
"""Disassemble selected Gang Beasts startup methods from an ARM64 IL2CPP ELF."""
import re
import subprocess
import sys
from pathlib import Path

if len(sys.argv) != 4:
    raise SystemExit("usage: il2cpp_startup_disasm.py <libil2cpp.so> <dump.cs> <output.txt>")

binary, dump_path, output_path = map(Path, sys.argv[1:4])
dump = dump_path.read_text(encoding="utf-8", errors="replace")

classes = [
    "GlobalSceneLoader",
    "MonoSingleton",
    "Global",
    "GlobalCamera",
    "DontDestroyOnLoad",
    "GlobalSceneLoader.<>c",
    "GlobalSceneLoader.<Start>d__55",
    "GlobalSceneLoader._003CStart_003Ed__55",
    "GlobalSceneLoader._003CLoadGlobal_003Ed__48",
    "GlobalSceneLoader._003CLoadAsyncResources_003Ed__49",
    "GlobalSceneLoader._003CLoadMenu_003Ed__50",
    "GlobalSceneLoader._003CFadeLoading_003Ed__51",
    "GlobalSceneLoader._003CDisplaySplashScreen_003Ed__52",
    "GlobalSceneLoader.<LoadGlobal>d__48",
    "GlobalSceneLoader.<LoadAsyncResources>d__49",
    "GlobalSceneLoader.<LoadMenu>d__50",
    "GlobalSceneLoader.<FadeLoading>d__51",
    "GlobalSceneLoader.<DisplaySplashScreen>d__52",
    "StartupLoader",
    "GraphicsManager",
    "PersistantButtonController",
    # Include the full scene-data and spawn-list implementations: these are
    # dependencies of SceneLoader.BeginAsyncLoading and must be checked against
    # the Android IL2CPP build, not reconstructed from signatures alone.
    "SceneLoader",
    "SceneData",
    "SpawnList",
    "WavesData",
    "RumbleData",
    "FootballData",
    "CaptureTheFlagData",
    "KingOfTheHillData",
    "NetObjectRegistery",
    "WavesData",
    "RumbleData",
    "FootballData",
    "CaptureTheFlagData",
    "KingOfTheHillData",
    "SpawnPatternCarrier",
    "SceneAudioConfig",
    "LoadScreenSystem",
    "AudioResourceLoader",
    "LocalizationLoader",
    "UnityInputSystemManager",
    "ResourceLoader",
    "GlobalManager",
    "SaveLoad",
    "SaveDatabase",
    "CostumeSaveLoad",
    "SystemSaveLoad",
    "LobbyManager",
    "LoadResourceTask",
    "LoadScreenDisplayHandler",
    "LoadingScreenArchive",
    "StartupLoader.StringEvent",
    "StartupLoader._003CReadyChecker_003Ed__13",
    "StartupLoader._003CReadyChecker_003Ed__14",
    "StartupLoader.<ReadyChecker>d__14",
    "GlobalManager",
    "GlobalManager._003CLoadAudioLevelsRoutine_003Ed__27",
    "GlobalManager.<LoadAudioLevelsRoutine>d__29",
    "GlobalManager._003CActionWrapper_003Ed__33",
    "GlobalManager.<ActionWrapper>d__35",
    "Bootstrapper",
    "CameraBootstrapper",
    "DeviceBootstrapper",
    "HostBootstrapper",
    "PlatformBootstrapper",
    "NetworkBootstrapper",
    "NetworkBootstrapper._003CDelayClientBoot_003Ed__25",
    "NetworkBootstrapper.<DelayClientBoot>d__26",
    "CoreNetBootstrapper",
    "CoreNetBootstrapper._003COnSessionDataInternal_003Ed__8",
    "CoreNetBootstrapper.<OnSessionDataInternal>d__10",
    "CoreNetBootstrapper._003COnReset_003Ed__18",
    "CoreNetBootstrapper.<OnReset>d__20",
    "CSStartupCalls",
    "BasePlatformManager",
    "NonePlatformManager",
    "PlatformManager",
    "GBClientPlatformManager",
    "GBServerPlatformManager",
    "AssetsDownloader",
    "AssetsDownloader.<Download>d__16",
    "AssetsDownloader.<StartDownload>d__17",
    "AssetsDownloader._003CDownload_003Ed__16",
    "AssetsDownloader._003CStartDownload_003Ed__17",
    "GBConfigLoader",
    "GBConfigResourceLoader",
    "AudioLoader",
    "AudioResourceLoader",
    "AudioResourceLoader._003CLoadAudioConfigs_003Ed__19",
    "AudioResourceLoader.<LoadAudioConfigs>d__20",
    "LocalizationLoader",
    "LocalizationLoader._003CDownloadLocalizations_003Ed__5",
    "LocalizationLoader._003CPreloadDefaultTable_003Ed__6",
    "LocalizationLoader.<DownloadLocalizations>d__5",
    "LocalizationLoader.<PreloadDefaultTable>d__6",
    "SceneLoader",
    "SceneLoadTask",
    "GlobalCameraMarker",
    "CMOffsets",
    "KawaseBlur",
    "AnimFloat",
    "ForceBeastTarget",
    "SceneLoader.<DownloadScenes>d__49",
    "PersistantButtonController",
    "PersistantButtonController.<LoadConfigs>d__34",
    "LoadScreenSystem",
    "StringLoader",
    "ResourceCache",
    "ResourceObject",
    "ResourceLoader",
    "StringResourceCache",
    "AddressableDataCache.AssetData",
    "AddressableDataCache",
    "CostumePool",
    "CostumePool.<LoadCostumeAssets>d__35",
    "CostumePool._003CLoadCostumeAssets_003Ed__32",
    "CostumePool.<LoadPlayerDataStepped>d__39",
    "CostumePool._003CLoadCostumeAssets_003Ed__32",
    "CostumePool._003CLoadPlayerDataStepped_003Ed__36",
    "CostumePool._003CLoadPlayerDataStepped_003Ed__36",
    "CostumesAssetBundleLoader._003CLoadCostumeDatabases_003Ed__17",
    "CostumesAssetBundleLoader.<LoadCostumeDatabases>d__18",
    "CostumesAssetBundleLoader",
    "CostumePool._003CLoadCostumeAssets_003Ed__32",
    "CostumePool._003CLoadPlayerDataStepped_003Ed__36",
    "CostumePool.<LoadCostumeAssets>d__35",
    "CostumePool.<LoadPlayerDataStepped>d__39",
    "CostumeDatabase._003CLoad_003Ed__12",
    "CostumeDatabase.<Load>d__13",
    "CostumeDatabase.<>c__DisplayClass23_0",
    "CostumeDatabase.<>c",
    "CostumeDatabase",
    "CostumePresetDatabase",
    "CostumeObject",
    "Resources.OnLoaded",
    "Resources.LoadItem",
    "Resources.LoadObject<T>",
    "Resources.LoadLoadedItem.<>c__DisplayClass2_0",
    "Resources.LoadLoadedItem",
    "Resources",
]

def class_body(name):
    header = re.compile(
        r"(?m)^[ \t]*(?:(?:public|private|protected|internal|static|sealed|abstract|partial)\s+)*class\s+"
        + re.escape(name) + r"(?=[\s:<])"
    )
    match = header.search(dump)
    if not match:
        return None
    start = dump.find("{", match.start())
    if start < 0:
        return None
    depth = 0
    for pos in range(start, len(dump)):
        if dump[pos] == "{":
            depth += 1
        elif dump[pos] == "}":
            depth -= 1
            if depth == 0:
                return dump[start + 1:pos]
    return None

all_rvas = sorted({
    int(value, 16)
    for value in re.findall(r"(?:// RVA:|\|-RVA:) 0x([0-9A-Fa-f]+)", dump)
})
entries = []
missing_classes = []
for cls in classes:
    body = class_body(cls)
    if body is None:
        missing_classes.append(cls)
        continue
    for match in re.finditer(r"(?m)// RVA: 0x([0-9A-Fa-f]+)[^\n]*\n[ \t]*([^\n]+)", body):
        signature = match.group(2).strip()
        if "(" not in signature:
            continue
        method = signature.split("(", 1)[0].split()[-1]
        entries.append((cls, method, int(match.group(1), 16)))

# IL2CPP generic sharing stores concrete native instantiations in
# GenericInstMethod blocks rather than ordinary // RVA declarations.
generic_pattern = re.compile(
    r"(?m)^\s*\|-RVA: 0x([0-9A-Fa-f]+)[^\n]*\n\s*\|-([^\n]+)"
)
for match in generic_pattern.finditer(dump):
    rva = int(match.group(1), 16)
    name = match.group(2).strip()
    if name.startswith("LoadResourceTask<object>."):
        entries.append(("LoadResourceTask<object>", name.split(".", 1)[1], rva))
    elif name == "Resources.Load<object>" and rva in (0x1473E08, 0x14740A8):
        signature = "string-key" if rva == 0x1473E08 else "asset-reference"
        entries.append(("GB.Core.Resources", "Load<object>_" + signature, rva))

unique = {}
for cls, method, rva in entries:
    unique.setdefault((method, rva), (cls, method, rva))
entries = sorted(unique.values(), key=lambda item: item[2])

index_lines = ["Gang Beasts Android IL2CPP startup method index", ""]
for cls, method, rva in entries:
    index_lines.append(f"0x{rva:08X}  {cls}.{method}")
index_path = output_path.with_name("startup-method-index.txt")
index_path.parent.mkdir(parents=True, exist_ok=True)
index_path.write_text("\n".join(index_lines) + "\n", encoding="utf-8")

range_lines = ["Exact IL2CPP method ranges (end address is exclusive)", ""]
for cls, method, rva in entries:
    following = next((value for value in all_rvas if value > rva), rva + 0x1000)
    stop = max(rva + 4, following)
    range_lines.append(f"0x{rva:08X} 0x{stop:08X}  {cls}.{method}")
range_path = output_path.with_name("startup-method-ranges.txt")
range_path.write_text("\n".join(range_lines) + "\n", encoding="utf-8")

lines = [
    "Gang Beasts Android IL2CPP startup-path disassembly",
    f"Binary: {binary}",
    f"Metadata dump: {dump_path}",
    "Addresses are ELF RVAs from Il2CppDumper; each window ends at the next known method entry.",
    f"Selected methods found: {len(entries)}",
    f"Classes not found: {len(missing_classes)}",
    *[f"  MISSING: {name}" for name in missing_classes],
    "",
]
for cls, method, rva in entries:
    following = next((value for value in all_rvas if value > rva), rva + 0x1000)
    stop = max(rva + 4, following)
    command = [
        "aarch64-linux-gnu-objdump", "-d", "-M", "no-aliases",
        f"--start-address=0x{rva:x}", f"--stop-address=0x{stop:x}", str(binary)
    ]
    result = subprocess.run(command, text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    lines.extend([
        "",
        "=" * 88,
        f"{cls}.{method}  RVA=0x{rva:x}  STOP=0x{stop:x}",
        "=" * 88,
        result.stdout.rstrip() if result.returncode == 0 else f"objdump failed ({result.returncode}):\n{result.stdout}",
    ])

output_path.parent.mkdir(parents=True, exist_ok=True)
output_path.write_text("\n".join(lines) + "\n", encoding="utf-8")
print(f"Wrote {len(entries)} method disassemblies to {output_path}")
print(f"Wrote method index to {index_path}")
if not entries:
    raise SystemExit("No startup methods matched the IL2CPP dump; refusing to publish an empty disassembly.")
