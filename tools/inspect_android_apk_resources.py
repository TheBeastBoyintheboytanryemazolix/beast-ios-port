#!/usr/bin/env python3
"""Inspect a Gang Beasts Android APK and extract only small Unity Addressables metadata.

This script never modifies the Unity project. It writes a manifest and copies catalog,
hash, settings, and runtime initialization metadata into the chosen output directory.
"""
from __future__ import annotations

import argparse
import json
import os
import re
import zipfile
from pathlib import Path

CATALOG_NAMES = re.compile(r"(^|/)(catalog\\.(json|hash)|settings\\.json|addressables_content_state\\.bin)$", re.I)
ADDRESSABLE_PATH = re.compile(r"(^|/)(aa|addressables)(/|$)", re.I)
UNITY_DATA = re.compile(r"(^|/)(globalgamemanagers|globalgamemanagers\\.assets|resources\\.assets|boot\\.config|data\\.unity3d)$", re.I)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("apk", type=Path, help="Path to the original APK")
    parser.add_argument("--out", type=Path, default=Path("apk_resource_inspection"))
    parser.add_argument("--extract-addressables", action="store_true",
                        help="Also extract all assets/aa and StreamingAssets/aa entries (may be large)")
    args = parser.parse_args()

    if not args.apk.is_file():
        parser.error(f"APK does not exist: {args.apk}")

    args.out.mkdir(parents=True, exist_ok=True)
    rows = []
    total_aa = 0
    total_catalog = 0

    with zipfile.ZipFile(args.apk) as apk:
        for info in apk.infolist():
            if info.is_dir():
                continue
            name = info.filename
            is_aa = bool(ADDRESSABLE_PATH.search(name))
            is_catalog = bool(CATALOG_NAMES.search(name))
            is_unity_data = bool(UNITY_DATA.search(name))
            if is_aa:
                total_aa += info.file_size
            if is_catalog:
                total_catalog += info.file_size
            if is_aa or is_catalog or is_unity_data:
                rows.append({
                    "path": name,
                    "size": info.file_size,
                    "compressed_size": info.compress_size,
                    "addressables_path": is_aa,
                    "catalog_or_settings": is_catalog,
                    "unity_runtime_metadata": is_unity_data,
                })

        manifest = {
            "apk": args.apk.name,
            "apk_size": args.apk.stat().st_size,
            "addressables_uncompressed_bytes": total_aa,
            "catalog_metadata_bytes": total_catalog,
            "matching_file_count": len(rows),
            "files": sorted(rows, key=lambda x: x["path"].lower()),
        }
        (args.out / "manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")

        if args.extract_addressables:
            prefix_candidates = ("assets/aa/", "assets/bin/data/streamingassets/aa/")
            for info in apk.infolist():
                if info.is_dir():
                    continue
                normalized = info.filename.lower()
                if not any(normalized.startswith(p) for p in prefix_candidates):
                    continue
                target = args.out / "addressables" / info.filename
                target.parent.mkdir(parents=True, exist_ok=True)
                with apk.open(info) as src, target.open("wb") as dst:
                    while True:
                        block = src.read(1024 * 1024)
                        if not block:
                            break
                        dst.write(block)

        # Extract small metadata files only, preserving their APK-relative paths.
        for info in apk.infolist():
            if info.is_dir() or not CATALOG_NAMES.search(info.filename):
                continue
            target = args.out / "metadata" / info.filename
            target.parent.mkdir(parents=True, exist_ok=True)
            with apk.open(info) as src, target.open("wb") as dst:
                dst.write(src.read())

    print(f"Manifest: {args.out / 'manifest.json'}")
    print(f"Matched files: {len(rows)}")
    print(f"Addressables size (uncompressed): {total_aa:,} bytes")
    print(f"Catalog/settings metadata: {total_catalog:,} bytes")
    print("Only small metadata was extracted." if not args.extract_addressables else
          f"Addressables files extracted under: {args.out / 'addressables'}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
