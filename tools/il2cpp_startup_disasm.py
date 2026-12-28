#!/usr/bin/env python3
"""Disassemble selected Gang Beasts startup methods from an ARM64 IL2CPP ELF."""
import re
import subprocess
import sys
from pathlib import Path

binary, dump_path, output_path = map(Path, sys.argv[1:4])
dump = dump_path.read_text(encoding="utf-8", errors="replace")
classes = [
    "GlobalSceneLoader",
    "GlobalSceneLoader.<>c",
    "GlobalSceneLoader.<Start>d__55",
    "GlobalSceneLoader.<LoadGlobal>d__48",
    "GlobalSceneLoader.<LoadAsyncResources>d__49",
    "GlobalSceneLoader.<LoadMenu>d__50",
    "GlobalSceneLoader.<FadeLoading>d__51",
    "GlobalSceneLoader.<DisplaySplashScreen>d__52",
    "StartupLoader",
    "StartupLoader.StringEvent",
    "StartupLoader._003CReadyChecker_003Ed__13",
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
    "GBConfigLoader",
    "GBConfigResourceLoader",
    "AudioLoader",
    "AudioResourceLoader",
    "AudioResourceLoader._003CLoadAudioConfigs_003Ed__19",
    "AudioResourceLoader.<LoadAudioConfigs>d__20",
    "LocalizationLoader",
    "SceneLoader",
    "StringLoader",
    "ResourceCache",
]
def class_body(name):
    header = re.compile(
        r"(?m)^[ \\t]*(?:(?:public|private|protected|internal|static|sealed|abstract|partial)\\s+)*class\\s+"
        + re.escape(name) + r"(?=[\\s:<])"
    )
    match = header.search(dump)
    if not match:
        return None
    start = dump.find("{", match.start())
    depth = 0
    for pos in range(start, len(dump)):
        if dump[pos] == "{":
            depth += 1
        elif dump[pos] == "}":
            depth -= 1
            if depth == 0:
                return dump[start + 1:pos]
    return None

all_rvas = sorted({int(x, 16) for x in re.findall(r"// RVA: 0x([0-9A-Fa-f]+)", dump)})
entries = []
for cls in classes:
    body = class_body(cls)
    if body is None:
        continue
    for match in re.finditer(r"(?m)// RVA: 0x([0-9A-Fa-f]+)[^\\n]*\\n[ \\t]*([^\\n]+)", body):
        signature = match.group(2).strip()
        if "(" not in signature or "{" not in signature or "}" not in signature:
            continue
        method = signature.split("(", 1)[0].split()[-1]
        entries.append((cls, method, int(match.group(1), 16)))

unique = {}
for cls, method, rva in entries:
    unique.setdefault((method, rva), (cls, method, rva))
entries = sorted(unique.values(), key=lambda item: item[2])

index_lines = ["Gang Beasts Android IL2CPP startup method index", ""]
for cls, method, rva in entries:
    index_lines.append(f"0x{rva:08X}  {cls}.{method}")
output_path.with_name("startup-method-index.txt").write_text("\n".join(index_lines) + "\n", encoding="utf-8")

lines = [
    "Gang Beasts Android IL2CPP startup-path disassembly",
    f"Binary: {binary}",
    f"Metadata dump: {dump_path}",
    "Addresses are ELF RVAs from Il2CppDumper; each window ends at the next known method entry or 0x300 bytes.",
    f"Selected methods found: {len(entries)}",
    "",
]
for cls, method, rva in entries:
    following = next((x for x in all_rvas if x > rva), rva + 0x1000)
    stop = following
    if stop <= rva:
        stop = rva + 4
    cmd = [
        "aarch64-linux-gnu-objdump", "-d", "-M", "no-aliases",
        f"--start-address=0x{rva:x}", f"--stop-address=0x{stop:x}", str(binary)
    ]
    result = subprocess.run(cmd, text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    lines.extend([f"\\n{'=' * 88}", f"{cls}.{method}  RVA=0x{rva:x}  STOP=0x{stop:x}", "=" * 88])
    lines.append(result.stdout.rstrip() if result.returncode == 0 else f"objdump failed ({result.returncode}):\\n{result.stdout}")

output_path.parent.mkdir(parents=True, exist_ok=True)
output_path.write_text("\\n".join(lines) + "\\n", encoding="utf-8")
print(f"Wrote {len(entries)} method disassemblies to {output_path}")
