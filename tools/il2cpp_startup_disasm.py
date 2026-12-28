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
    "GlobalSceneLoader.<Start>d__55",
    "GlobalSceneLoader.<LoadGlobal>d__48",
    "GlobalSceneLoader.<LoadAsyncResources>d__49",
    "GlobalSceneLoader.<LoadMenu>d__50",
    "GlobalSceneLoader.<DisplaySplashScreen>d__52",
    "StartupLoader",
    "StartupLoader.<ReadyChecker>d__13",
    "StartupLoader.<ReadyChecker>d__14",
    "GlobalManager",
    "GlobalManager.<LoadAudioLevelsRoutine>d__27",
    "Bootstrapper",
    "PlatformBootstrapper",
    "DeviceBootstrapper",
    "CameraBootstrapper",
    "NetworkBootstrapper",
    "NetworkBootstrapper.<DelayClientBoot>d__26",
    "CoreNetBootstrapper",
    "CoreNetBootstrapper.<OnSessionDataInternal>d__10",
    "CSStartupCalls",
    "BasePlatformManager",
    "NonePlatformManager",
    "AudioResourceLoader",
    "AudioResourceLoader.<LoadAudioConfigs>d__20",
    "GBConfigLoader",
    "LanguageLoader",
    "StringLoader",
    "ResourceCache",
]

def class_body(name):
    match = re.search(r"(?m)^class\s+" + re.escape(name) + r"\b[^\n]*\n\{", dump)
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

# Every method entry is used to estimate a safe disassembly window.
all_rvas = sorted({int(x, 16) for x in re.findall(r"// RVA: 0x([0-9A-Fa-f]+)", dump)})
entries = []
for cls in classes:
    body = class_body(cls)
    if body is None:
        continue
    pattern = re.compile(
        r"(?m)// RVA: 0x([0-9A-Fa-f]+)[^\\n]*\\n\\s*([^\\n]+?\\([^;\\n]*\\)\\s*\\{\\s*\\})"
    )
    for match in pattern.finditer(body):
        signature = match.group(2).split("(", 1)[0].strip()\n        method = signature.split()[-1]\n        entries.append((cls, method, int(match.group(1), 16)))

# Deduplicate aliases and retain the most informative type/method label.
unique = {}
for cls, method, rva in entries:
    unique.setdefault((method, rva), (cls, method, rva))
entries = sorted(unique.values(), key=lambda item: item[2])

lines = [
    "Gang Beasts Android IL2CPP startup-path disassembly",
    f"Binary: {binary}",
    f"Metadata dump: {dump_path}",
    "Addresses are ELF RVAs from Il2CppDumper; windows stop at the next known method entry or 0x300 bytes.",
    f"Selected methods found: {len(entries)}",
    "",
]
for cls, method, rva in entries:
    following = [x for x in all_rvas if x > rva]
    stop = min(rva + 0x300, following[0] if following else rva + 0x300)
    if stop <= rva:
        stop = rva + 4
    cmd = [
        "aarch64-linux-gnu-objdump", "-d", "-M", "no-aliases",
        f"--start-address=0x{rva:x}", f"--stop-address=0x{stop:x}", str(binary)
    ]
    result = subprocess.run(cmd, text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    lines.extend([f"\n{'=' * 88}", f"{cls}.{method}  RVA=0x{rva:x}  STOP=0x{stop:x}", "=" * 88])
    lines.append(result.stdout.rstrip() if result.returncode == 0 else f"objdump failed ({result.returncode}):\n{result.stdout}")

output_path.parent.mkdir(parents=True, exist_ok=True)
output_path.write_text("\n".join(lines) + "\n", encoding="utf-8")
print(f"Wrote {len(entries)} method disassemblies to {output_path}")
