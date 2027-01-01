#!/usr/bin/env python3
"""Inspecciona una copia de Another Crab's Treasure y resume su estructura técnica.

Solo lee metadatos (nombres, tamaños, firmas de versión). No copia ni modifica
archivos del juego. Uso:

    python3 tools/inspect_game.py "/ruta/Another Crab's Treasure" --json informe.json

El informe no incluye rutas absolutas ni nombres de usuario.
"""

from __future__ import annotations

import argparse
import json
import os
import re
import sys
from collections import Counter, defaultdict

UNITY_VERSION_RE = re.compile(rb"20\d{2}\.\d+\.\d+[abfp]\d+")
KEY_MANAGED = [
    "Assembly-CSharp.dll",
    "Assembly-CSharp-firstpass.dll",
    "FMODUnity.dll",
    "FMODUnityResonance.dll",
    "Rewired_Core.dll",
    "Rewired_Windows.dll",
    "Ink-Libraries.dll",
    "com.rlabrecque.steamworks.net.dll",
    "Unity.Postprocessing.Runtime.dll",
    "sc.posteffects.runtime.dll",
    "AmplifyImpostors.dll",
    "Epic.OnlineServices.dll",
    "com.Epic.OnlineServices.dll",
    "com.playeveryware.eos.dll",
]
KEY_NATIVE = [
    "fmod.dll",
    "fmodstudio.dll",
    "Rewired_Windows.dll",
    "steam_api64.dll",
    "EOSSDK-Win64-Shipping.dll",
    "EOSSDK-Win32-Shipping.dll",
]


def human(n: float) -> str:
    for unit in ("B", "KB", "MB", "GB", "TB"):
        if abs(n) < 1024 or unit == "TB":
            return f"{n:.1f} {unit}" if unit != "B" else f"{int(n)} B"
        n /= 1024
    return f"{n:.1f} TB"


def find_data_dir(path: str) -> str:
    path = os.path.abspath(path)
    if os.path.basename(path).endswith("_Data") and os.path.isdir(path):
        return path
    if os.path.isdir(path):
        for name in sorted(os.listdir(path)):
            full = os.path.join(path, name)
            if name.endswith("_Data") and os.path.isdir(full):
                return full
    raise SystemExit(f"No encuentro una carpeta *_Data en: {path}")


def read_head(path: str, limit: int = 512 * 1024) -> bytes:
    try:
        with open(path, "rb") as fh:
            return fh.read(limit)
    except OSError:
        return b""


def detect_unity_version(data_dir: str, game_root: str) -> dict:
    """Busca la versión de Unity en globalgamemanagers, boot.config y UnityPlayer.dll."""
    found = {}

    ggm = os.path.join(data_dir, "globalgamemanagers")
    if os.path.isfile(ggm):
        m = UNITY_VERSION_RE.search(read_head(ggm, 4096))
        if m:
            found["globalgamemanagers"] = m.group().decode()

    boot = os.path.join(data_dir, "boot.config")
    if os.path.isfile(boot):
        try:
            text = open(boot, "r", errors="ignore").read()
        except OSError:
            text = ""
        found["boot.config"] = text.strip()

    for candidate in ("UnityPlayer.dll", os.path.join("..", "UnityPlayer.dll")):
        player = os.path.normpath(os.path.join(data_dir, candidate))
        if os.path.isfile(player):
            head = read_head(player, 2 * 1024 * 1024)
            m = UNITY_VERSION_RE.search(head)
            if m:
                found["UnityPlayer.dll"] = m.group().decode()
                break
            # A veces la versión está en UTF-16LE dentro de recursos PE.
            try:
                text = head.decode("utf-16-le", errors="ignore")
                m = UNITY_VERSION_RE.search(text.encode("latin1", errors="ignore"))
                if m:
                    found["UnityPlayer.dll"] = m.group().decode()
                    break
            except Exception:
                pass

    if "UnityPlayer.dll" not in found and os.path.isfile(os.path.join(game_root, "UnityPlayer.dll")):
        head = read_head(os.path.join(game_root, "UnityPlayer.dll"), 2 * 1024 * 1024)
        m = UNITY_VERSION_RE.search(head)
        if m:
            found["UnityPlayer.dll"] = m.group().decode()

    return found


def walk_files(base: str):
    for dirpath, _dirnames, filenames in os.walk(base):
        for name in filenames:
            full = os.path.join(dirpath, name)
            try:
                size = os.path.getsize(full)
            except OSError:
                size = 0
            rel = os.path.relpath(full, base).replace(os.sep, "/")
            yield rel, size


def summarize_files(files: list[tuple[str, int]], top: int = 15) -> dict:
    by_ext = defaultdict(lambda: {"count": 0, "bytes": 0})
    for rel, size in files:
        ext = os.path.splitext(rel)[1].lower() or "(sin extensión)"
        by_ext[ext]["count"] += 1
        by_ext[ext]["bytes"] += size
    largest = sorted(files, key=lambda x: x[1], reverse=True)[:top]
    return {
        "file_count": len(files),
        "total_bytes": sum(s for _, s in files),
        "by_extension": {
            k: {"count": v["count"], "bytes": v["bytes"]}
            for k, v in sorted(by_ext.items(), key=lambda kv: kv[1]["bytes"], reverse=True)
        },
        "largest": [{"path": p, "bytes": s} for p, s in largest],
    }


def inspect(game_path: str) -> dict:
    game_path = os.path.abspath(game_path)
    data_dir = find_data_dir(game_path)
    game_root = os.path.dirname(data_dir) if data_dir != game_path else game_path
    data_name = os.path.basename(data_dir)
    report: dict = {
        "schema": 1,
        "game": "Another Crab's Treasure",
        "data_dir": data_name,
    }

    report["unity_version_signatures"] = detect_unity_version(data_dir, game_root)

    # Ejecutables y raíz
    root_entries = []
    try:
        for name in sorted(os.listdir(game_root)):
            full = os.path.join(game_root, name)
            if os.path.isfile(full):
                root_entries.append({"name": name, "bytes": os.path.getsize(full)})
    except OSError:
        pass
    report["game_root_files"] = root_entries

    # Backend de scripts
    managed_dir = os.path.join(data_dir, "Managed")
    gameassembly = os.path.isfile(os.path.join(game_root, "GameAssembly.dll")) or os.path.isdir(
        os.path.join(data_dir, "il2cpp_data")
    )
    managed_dlls = []
    if os.path.isdir(managed_dir):
        managed_dlls = [n for n in sorted(os.listdir(managed_dir)) if n.lower().endswith(".dll")]
    report["scripting_backend"] = {
        "mono_assembly_csharp": "Assembly-CSharp.dll" in managed_dlls,
        "il2cpp_artifacts": bool(gameassembly),
        "managed_dll_count": len(managed_dlls),
        "managed_dll_total_bytes": sum(
            os.path.getsize(os.path.join(managed_dir, n)) for n in managed_dlls
        ),
        "key_assemblies": {
            n: (n in managed_dlls) for n in KEY_MANAGED
        },
    }

    # Plugins nativos
    natives = []
    for sub in ("Plugins", "Plugins/x86_64", "Plugins/x86"):
        folder = os.path.join(data_dir, sub)
        if os.path.isdir(folder):
            for name in sorted(os.listdir(folder)):
                full = os.path.join(folder, name)
                if os.path.isfile(full):
                    natives.append(
                        {
                            "path": os.path.relpath(full, data_dir).replace(os.sep, "/"),
                            "bytes": os.path.getsize(full),
                            "key": name.lower() in {k.lower() for k in KEY_NATIVE},
                        }
                    )
    report["native_plugins"] = natives

    eos_native = any(
        "eossdk" in p["path"].lower() for p in natives
    )
    report["services_hint"] = {
        "steamworks_managed": "com.rlabrecque.steamworks.net.dll" in managed_dlls,
        "steam_api_native": any(
            p["path"].lower().endswith("steam_api64.dll") for p in natives
        ),
        "epic_eos_managed": any(
            n in managed_dlls
            for n in (
                "Epic.OnlineServices.dll",
                "com.Epic.OnlineServices.dll",
                "com.playeveryware.eos.dll",
            )
        ),
        "epic_eos_native": eos_native,
    }

    # StreamingAssets
    streaming = os.path.join(data_dir, "StreamingAssets")
    if os.path.isdir(streaming):
        files = list(walk_files(streaming))
        report["streaming_assets"] = summarize_files(files, top=20)
        report["fmod_banks"] = [
            {"path": p, "bytes": s}
            for p, s in sorted(files, key=lambda x: x[1], reverse=True)
            if p.lower().endswith(".bank")
        ][:50]
        interesting_ext = (".mp4", ".webm", ".avi", ".mov", ".bk2", ".usm", ".unity3d", ".bundle", ".json", ".ink", ".bytes", ".dat", ".csv")
        report["streaming_assets_notable"] = [
            {"path": p, "bytes": s}
            for p, s in sorted(files, key=lambda x: x[1], reverse=True)
            if p.lower().endswith(interesting_ext)
        ][:60]
    else:
        report["streaming_assets"] = None

    # Archivos de datos de Unity en la carpeta _Data (nivel superior)
    data_files = []
    try:
        for name in sorted(os.listdir(data_dir)):
            full = os.path.join(data_dir, name)
            if os.path.isfile(full):
                data_files.append((name, os.path.getsize(full)))
    except OSError:
        pass
    report["data_files"] = summarize_files(data_files, top=25)

    # Assets de nivel/shared
    levels = [n for n, _ in data_files if re.fullmatch(r"level\d+", n)]
    shared = [n for n, _ in data_files if re.fullmatch(r"sharedassets\d+\.assets", n)]
    report["assets_layout"] = {
        "levels_count": len(levels),
        "sharedassets_count": len(shared),
        "has_resources_assets": any(n == "resources.assets" for n, _ in data_files),
        "has_globalgamemanagers": any(n == "globalgamemanagers" for n, _ in data_files),
        "has_globalgamemanagers_assets": any(n == "globalgamemanagers.assets" for n, _ in data_files),
        "res_s_count": sum(1 for n, _ in data_files if n.lower().endswith(".ress")),
        "bundle_count": sum(1 for n, _ in data_files if n.lower().endswith((".unity3d", ".bundle"))),
    }

    # Tamaño total de la carpeta _Data
    all_data_files = list(walk_files(data_dir))
    report["data_dir_total_bytes"] = sum(s for _, s in all_data_files)

    # Notas fijas
    report["notes"] = {
        "pc_save_path": "%USERPROFILE%\\AppData\\LocalLow\\Aggro Crab\\AnotherCrabsTreasure",
        "save_extension": ".crab",
    }
    return report


def print_report(r: dict) -> None:
    print("=" * 72)
    print("Another Crab's Treasure — informe de inspección")
    print("=" * 72)
    u = r["unity_version_signatures"]
    print(f"Carpeta _Data: {r['data_dir']}")
    print(f"Versión de Unity (firmas): {u.get('globalgamemanagers') or u.get('UnityPlayer.dll') or 'no detectada'}")
    if "UnityPlayer.dll" in u:
        print(f"  UnityPlayer.dll: {u['UnityPlayer.dll']}")
    sb = r["scripting_backend"]
    backend = "Mono" if sb["mono_assembly_csharp"] else "IL2CPP" if sb["il2cpp_artifacts"] else "desconocido"
    print(f"Backend de scripts: {backend}  (DLLs gestionadas: {sb['managed_dll_count']})")
    missing = [k for k, v in sb["key_assemblies"].items() if not v]
    present = [k for k, v in sb["key_assemblies"].items() if v]
    print(f"  Clave presentes: {', '.join(present) or '-'}")
    print(f"  Clave ausentes:  {', '.join(missing) or '-'}")
    sh = r.get("services_hint", {})
    svc = []
    if sh.get("steamworks_managed") or sh.get("steam_api_native"):
        svc.append("Steamworks")
    if sh.get("epic_eos_managed") or sh.get("epic_eos_native"):
        svc.append("Epic Online Services (EOS)")
    if svc:
        print(f"  Servicios detectados: {', '.join(svc)}")
    if r["native_plugins"]:
        print("Plugins nativos:")
        for p in r["native_plugins"]:
            mark = " *" if p["key"] else ""
            print(f"  - {p['path']} ({human(p['bytes'])}){mark}")
    al = r["assets_layout"]
    print(
        f"Assets: {al['levels_count']} niveles, {al['sharedassets_count']} sharedassets, "
        f"{al['res_s_count']} .resS, {al['bundle_count']} bundles"
    )
    print(f"Tamaño carpeta _Data: {human(r['data_dir_total_bytes'])}")
    if r["streaming_assets"]:
        sa = r["streaming_assets"]
        print(f"StreamingAssets: {sa['file_count']} archivos, {human(sa['total_bytes'])}")
        for b in r["fmod_banks"][:10]:
            print(f"  banco: {b['path']} ({human(b['bytes'])})")
        if len(r["fmod_banks"]) > 10:
            print(f"  ... y {len(r['fmod_banks']) - 10} bancos más")
    print("Archivos más grandes de _Data:")
    for f in r["data_files"]["largest"][:10]:
        print(f"  - {f['path']} ({human(f['bytes'])})")
    print("Extensiones principales de _Data:")
    for ext, v in list(r["data_files"]["by_extension"].items())[:8]:
        print(f"  {ext}: {v['count']} archivos, {human(v['bytes'])}")
    print("=" * 72)


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description="Inspecciona una copia de Another Crab's Treasure.")
    ap.add_argument("game_path", help="Carpeta del juego (la que contiene AnotherCrabsTreasure_Data) o la propia carpeta _Data")
    ap.add_argument("--json", metavar="ARCHIVO", help="Escribe el informe completo en JSON")
    args = ap.parse_args(argv)

    report = inspect(args.game_path)
    print_report(report)
    if args.json:
        with open(args.json, "w", encoding="utf-8") as fh:
            json.dump(report, fh, indent=2, ensure_ascii=False)
            fh.write("\n")
        print(f"Informe JSON escrito en: {args.json}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
