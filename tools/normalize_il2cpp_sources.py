#!/usr/bin/env python3
"""Repair duplicate declarations emitted by the recovered IL2CPP C# exporter.

Only the selected Unity project's Assembly-CSharp source files are modified.
Unity assets, .meta GUIDs, scenes, Packages and ProjectSettings are untouched.
"""
from pathlib import Path
import re
import sys

PROJECT = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("GangBeastsUnityProject/ExportedProject")
ROOT = PROJECT / "Assets/Scripts/Assembly-CSharp"

TYPE_RE = re.compile(
    r"^\s*(?:(?:public|private|protected|internal|static|sealed|abstract|partial|unsafe|new)\s+)*"
    r"(?:class|struct|interface|enum)\s+([@\w<>.,]+)"
)
FIELD_RE = re.compile(
    r"^\s*(?:(?:public|private|protected|internal|static|readonly|volatile|const|new|unsafe|extern|event)\s+)+"
    r"[\w@.<>,?\[\]\s]+\s+@?\w+\s*(?:=\s*[^;{}]*)?;\s*$"
)
METHOD_RE = re.compile(
    r"^\s*(?:(?:public|private|protected|internal|static|virtual|override|abstract|sealed|extern|unsafe|new|async|partial)\s+)*"
    r"(?:[\w@.<>,?\[\]]+\s+)+[@\w]+\s*\([^;{}]*\)\s*\{?\s*$"
)

def brace_delta(line, state):
    delta = 0
    i = 0
    while i < len(line):
        ch = line[i]
        nxt = line[i + 1] if i + 1 < len(line) else ""
        if state == "block":
            if ch == "*" and nxt == "/":
                state = "code"
                i += 2
                continue
        elif state in ("string", "char"):
            quote = '"' if state == "string" else "'"
            if ch == "\\":
                i += 2
                continue
            if ch == quote:
                state = "code"
        else:
            if ch == "/" and nxt == "/":
                break
            if ch == "/" and nxt == "*":
                state = "block"
                i += 2
                continue
            if ch == '"':
                state = "string"
            elif ch == "'":
                state = "char"
            elif ch == "{":
                delta += 1
            elif ch == "}":
                delta -= 1
        i += 1
    return delta, state

def remove_trailing_attributes(output):
    while output and (
        not output[-1].strip()
        or output[-1].lstrip().startswith("[")
    ):
        output.pop()

def normalize_source(source):
    lines = source.splitlines(keepends=True)
    deduped = []
    iterator_attribute_seen = False
    for line in lines:
        stripped = line.strip()
        if "[IteratorStateMachine(" in line:
            if iterator_attribute_seen:
                continue
            iterator_attribute_seen = True
        elif stripped and not stripped.startswith("[") and not stripped.startswith("//"):
            iterator_attribute_seen = False
        deduped.append(line)

    output = []
    scopes = []
    depth = 0
    lexical_state = "code"
    skip_until_depth = None
    pending_type = None
    pending_method = None
    stats = {"fields": 0, "methods": 0, "nested_types": 0, "iterator_attributes": len(lines) - len(deduped)}

    for line in deduped:
        delta, next_state = brace_delta(line, lexical_state)
        before = depth

        if skip_until_depth is not None:
            depth += delta
            lexical_state = next_state
            if depth <= skip_until_depth:
                skip_until_depth = None
            continue

        while scopes and before < scopes[-1]["body_depth"]:
            scopes.pop()

        if pending_method is not None:
            if before == pending_method["header_depth"] and "{" in line:
                if not pending_method["duplicate"]:
                    output.append(line)
                depth += delta
                lexical_state = next_state
                if pending_method["duplicate"] and depth > before:
                    skip_until_depth = before
                pending_method = None
                continue
            if not pending_method["duplicate"]:
                output.append(line)
            depth += delta
            lexical_state = next_state
            continue

        type_match = TYPE_RE.match(line)
        if type_match and pending_type is None:
            pending_type = {
                "name": type_match.group(1),
                "start": len(output),
                "header_depth": before,
            }

        # ILSpy usually puts a class opening brace on the following line.
        # Keep the pending header, then open the scope when its brace appears.
        if pending_type is not None and before == pending_type["header_depth"] and "{" in line:
            name = pending_type["name"]
            start = pending_type["start"]
            parent = scopes[-1] if scopes and before == scopes[-1]["body_depth"] else None
            if parent and name in parent["nested_types"]:
                del output[start:]
                remove_trailing_attributes(output)
                depth += delta
                lexical_state = next_state
                if depth > before:
                    skip_until_depth = before
                stats["nested_types"] += 1
                pending_type = None
                continue

            if parent:
                parent["nested_types"].add(name)
            output.append(line)
            depth += delta
            lexical_state = next_state
            if depth > before:
                scopes.append({
                    "name": name,
                    "body_depth": depth,
                    "fields": set(),
                    "methods": set(),
                    "nested_types": set(),
                })
            pending_type = None
            continue

        if pending_type is not None:
            output.append(line)
            depth += delta
            lexical_state = next_state
            continue

        if scopes and before == scopes[-1]["body_depth"]:
            scope = scopes[-1]
            if FIELD_RE.match(line):
                signature = " ".join(line.strip().split())
                field_match = re.search(r"(@?\w+)\s*(?:=\s*[^;]*)?;\s*$", line)
                field_name = field_match.group(1) if field_match else signature
                if field_name in scope["fields"]:
                    remove_trailing_attributes(output)
                    stats["fields"] += 1
                    depth += delta
                    lexical_state = next_state
                    continue
                scope["fields"].add(field_name)
            elif METHOD_RE.match(line):
                signature = " ".join(line.strip().split())
                duplicate = signature in scope["methods"]
                if duplicate:
                    remove_trailing_attributes(output)
                    stats["methods"] += 1
                else:
                    scope["methods"].add(signature)

                if "{" in line:
                    if not duplicate:
                        output.append(line)
                    depth += delta
                    lexical_state = next_state
                    if duplicate and depth > before:
                        skip_until_depth = before
                    continue

                pending_method = {
                    "duplicate": duplicate,
                    "header_depth": before,
                }
                if not duplicate:
                    output.append(line)
                depth += delta
                lexical_state = next_state
                continue

        output.append(line)
        depth += delta
        lexical_state = next_state

    return "".join(output), stats

def remove_named_duplicate_fields(source, names):
    lines = source.splitlines(keepends=True)
    output = []
    seen = set()
    removed = 0
    for line in lines:
        if FIELD_RE.match(line):
            match = re.search(r"(@?\w+)\s*(?:=\s*[^;]*)?;\s*$", line)
            name = match.group(1) if match else None
            if name in names:
                if name in seen:
                    remove_trailing_attributes(output)
                    removed += 1
                    continue
                seen.add(name)
        output.append(line)
    return "".join(output), removed

def remove_duplicate_burst_methods(source):
    names = {
        "VectorSin_0024BurstManaged",
        "VectorCos_0024BurstManaged",
        "GerstnerOffset4_0024BurstManaged",
        "GetWavePosition_0024BurstManaged",
    }
    lines = source.splitlines(keepends=True)
    output = []
    seen = set()
    removed = 0
    i = 0
    header = re.compile(
        r"^\s*(?:(?:public|private|protected|internal|static|virtual|override|abstract|sealed|extern|unsafe|new|async|partial)\s+)*"
        r"(?:[\w@.<>,?\[\]]+\s+)+(@?\w+)\s*\("
    )
    while i < len(lines):
        line = lines[i]
        match = header.match(line)
        name = match.group(1) if match else None
        if name in names and name in seen:
            remove_trailing_attributes(output)
            removed += 1
            depth = 0
            started = False
            state = "code"
            while i < len(lines):
                delta, state = brace_delta(lines[i], state)
                if "{" in lines[i]:
                    started = True
                depth += delta
                i += 1
                if started and depth <= 0:
                    break
            continue
        if name in names:
            seen.add(name)
        output.append(line)
        i += 1
    return "".join(output), removed

def repair_serializer_indexer_interfaces(source):
    old = """\t\t\tpublic object this[string name]
\t\t\t{
\t\t\t\tget
\t\t\t\t{
\t\t\t\t\treturn null;
\t\t\t\t}
\t\t\t\tset
\t\t\t\t{
\t\t\t\t}
\t\t\t}"""
    new = """\t\t\tstring IMemberSink.this[string name]
\t\t\t{
\t\t\t\tset
\t\t\t\t{
\t\t\t\t}
\t\t\t}

\t\t\tobject IMemberSource.this[string name]
\t\t\t{
\t\t\t\tget
\t\t\t\t{
\t\t\t\t\treturn null;
\t\t\t\t}
\t\t\t}"""
    return source.replace(old, new, 1) if old in source else source

def main():
    if not ROOT.is_dir():
        raise SystemExit(f"Selected Unity script directory does not exist: {ROOT}")

    changed_files = 0
    totals = {"fields": 0, "methods": 0, "nested_types": 0, "iterator_attributes": 0}
    for path in sorted(ROOT.rglob("*.cs")):
        original = path.read_text(encoding="utf-8", errors="replace")
        normalized, stats = normalize_source(original)

        if path.name == "LobbyPlayerManager.cs":
            # The stale Action<int> field conflicts with the Action event below.
            normalized = re.sub(
                r"(?m)^\s*\[CompilerGenerated\]\s*\n\s*private static Action<int> m_OnMeJoined;\s*\n",
                "",
                normalized,
                count=1,
            )
            normalized, removed = remove_named_duplicate_fields(
                normalized,
                {"m_OnMeJoined", "m_OnAllawanceChange", "m_OnPlayerJoined",
                 "m_OnPlayerAllowed", "m_OnPlayerLeft", "m_OnNoRoomForMe"},
            )
            stats["fields"] += removed

        if path.name == "GertsnerHelpers.cs":
            normalized, removed = remove_duplicate_burst_methods(normalized)
            stats["methods"] += removed

        if path.name == "Serializer.cs":
            normalized = repair_serializer_indexer_interfaces(normalized)

        if normalized != original:
            path.write_text(normalized, encoding="utf-8")
            changed_files += 1
        for key, value in stats.items():
            totals[key] += value

    duplicate_initializer = ROOT / "-BurstDirectCallInitializer.cs"
    if duplicate_initializer.is_file():
        source = duplicate_initializer.read_text(encoding="utf-8", errors="replace")
        if not source.lstrip().startswith("#if false"):
            duplicate_initializer.write_text("#if false\n" + source + "\n#endif\n", encoding="utf-8")
            changed_files += 1

    assembly_info = ROOT / "Properties/AssemblyInfo.cs"
    if assembly_info.is_file():
        source = assembly_info.read_text(encoding="utf-8", errors="replace")
        cleaned = re.sub(
            r"(?m)^\s*\[assembly:\s*BurstCompiler\.StaticTypeReinit\([^\n]*\)\]\s*\n",
            "",
            source,
        )
        if cleaned != source:
            assembly_info.write_text(cleaned, encoding="utf-8")
            changed_files += 1

    job_registration = ROOT / "__JobReflectionRegistrationOutput__612557304.cs"
    if job_registration.is_file():
        source = job_registration.read_text(encoding="utf-8", errors="replace")
        cleaned = re.sub(r"(?m)^\s*\[Unity\.Jobs\.DOTSCompilerGenerated\]\s*\n", "", source)
        if cleaned != source:
            job_registration.write_text(cleaned, encoding="utf-8")
            changed_files += 1

    print(f"Normalized {changed_files} C# files under {ROOT}")
    print(
        "Removed duplicate declarations: "
        f"{totals['fields']} fields, {totals['methods']} methods, "
        f"{totals['nested_types']} nested types, "
        f"{totals['iterator_attributes']} iterator attributes."
    )

if __name__ == "__main__":
    main()
