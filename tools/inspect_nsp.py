#!/usr/bin/env python3
"""Inspecciona paquetes NSP de Nintendo Switch (metadatos y estructura PFS0).

Solo lee cabeceras PFS0 y los XML de metadatos (CNMT) que van en claro dentro del
NSP. No usa claves, no descifra contenido y no extrae archivos del juego.

Uso:
    python3 tools/inspect_nsp.py "/ruta/carpeta con NSP o archivo.nsp" --json informe_nsp.json
"""

from __future__ import annotations

import argparse
import glob
import json
import os
import struct
import sys
import xml.etree.ElementTree as ET

PFS0_MAGIC = b"PFS0"


def human(n: float) -> str:
    for unit in ("B", "KB", "MB", "GB", "TB"):
        if abs(n) < 1024 or unit == "TB":
            return f"{n:.1f} {unit}" if unit != "B" else f"{int(n)} B"
        n /= 1024
    return f"{n:.1f} TB"


def read_pfs0(path: str) -> dict:
    """Lee la tabla de contenidos de un PFS0 (NSP) sin extraer nada."""
    size = os.path.getsize(path)
    entries = []
    with open(path, "rb") as fh:
        header = fh.read(0x10)
        if len(header) != 0x10 or header[:4] != PFS0_MAGIC:
            raise ValueError("No es un PFS0/NSP válido")
        _magic, nfiles, strtab_size, _res = struct.unpack("<4sIII", header)
        raw = fh.read(nfiles * 0x18)
        names = fh.read(strtab_size)
        data_base = 0x10 + nfiles * 0x18 + strtab_size
        for i in range(nfiles):
            off, fsize, soff, _res2 = struct.unpack_from("<QQII", raw, i * 0x18)
            end = names.index(b"\0", soff)
            name = names[soff:end].decode("utf-8", errors="replace")
            entries.append({"name": name, "offset": data_base + off, "size": fsize})
            # Candado de cordura: no salir del archivo.
            if data_base + off + fsize > size:
                raise ValueError(f"Entrada fuera de rango: {name}")
    return {"path": path, "size": size, "entries": entries}


def read_cnmt_xml(path: str, entry: dict) -> str | None:
    if not entry["name"].endswith(".cnmt.xml"):
        return None
    with open(path, "rb") as fh:
        fh.seek(entry["offset"])
        raw = fh.read(entry["size"])
    return raw.decode("utf-8", errors="replace").lstrip("\ufeff")


def parse_cnmt(xml_text: str) -> dict:
    try:
        root = ET.fromstring(xml_text)
    except ET.ParseError:
        return {}
    out: dict = {
        "type": root.findtext("Type"),
        "id": root.findtext("Id"),
        "version": root.findtext("Version"),
        "required_system_version": root.findtext("RequiredSystemVersion"),
        "key_generation_min": root.findtext("KeyGenerationMin"),
        "original_id": root.findtext("OriginalId"),
        "contents": [],
    }
    for c in root.findall("Content"):
        out["contents"].append(
            {
                "type": c.findtext("Type"),
                "id": c.findtext("Id"),
                "size": int(c.findtext("Size") or 0),
                "key_generation": c.findtext("KeyGeneration"),
            }
        )
    return out


def inspect_nsp(path: str) -> dict:
    pfs0 = read_pfs0(path)
    report: dict = {
        "file": os.path.basename(path),
        "bytes": pfs0["size"],
        "format": "NSP (PFS0)",
        "entries": [
            {"name": e["name"], "bytes": e["size"]} for e in pfs0["entries"]
        ],
        "content_meta": [],
    }
    for e in pfs0["entries"]:
        xml_text = read_cnmt_xml(path, e)
        if xml_text is not None:
            meta = parse_cnmt(xml_text)
            if meta:
                report["content_meta"].append(meta)

    # Datos resumidos de los CNMT (sin hashes ni XML completo)
    titles = []
    for m in report["content_meta"]:
        titles.append(
            {
                "type": m.get("type"),
                "title_id": m.get("id"),
                "version": m.get("version"),
                "original_id": m.get("original_id"),
                "contents": [
                    {"type": c["type"], "bytes": c["size"]} for c in m.get("contents", [])
                ],
            }
        )
    report["titles"] = titles

    # Pistas de plataforma (sin contenido)
    names = [e["name"] for e in pfs0["entries"]]
    report["platform_hints"] = {
        "nintendo_switch_nsp": any(n.endswith((".nca", ".tik", ".cert")) for n in names),
        "has_cnmt_xml": any(n.endswith(".cnmt.xml") for n in names),
        "nca_count": sum(1 for n in names if n.endswith(".nca")),
    }
    return report


def find_nsps(path: str) -> list[str]:
    if os.path.isfile(path):
        return [path]
    if not os.path.isdir(path):
        raise SystemExit(f"No existe la ruta: {path}")
    found = sorted(glob.glob(os.path.join(path, "*.nsp")))
    if not found:
        found = sorted(glob.glob(os.path.join(path, "**", "*.nsp"), recursive=True))
    return found


def print_report(reports: list[dict], source: str) -> None:
    print("=" * 72)
    print("Informe de paquetes NSP (Nintendo Switch)")
    print("=" * 72)
    print(f"Origen: {source}")
    if not reports:
        print("No se encontraron archivos .nsp.")
        return
    for r in reports:
        print("-" * 72)
        print(f"{r['file']}  ({human(r['bytes'])})")
        for t in r["titles"]:
            version = t.get("version")
            try:
                version_txt = f"{version} (0x{int(version):X})" if version else "?"
            except ValueError:
                version_txt = str(version)
            print(f"  Tipo: {t.get('type')}  Title ID: {t.get('title_id')}  Versión: {version_txt}")
            if t.get("original_id"):
                print(f"  OriginalId: {t.get('original_id')}")
            for c in t.get("contents", []):
                print(f"    - {c['type']}: {human(c['bytes'])}")
        print("  Contenido del contenedor:")
        for e in r["entries"]:
            print(f"    - {e['name']} ({human(e['bytes'])})")
    print("=" * 72)
    print("Nota: un NSP es la versión de Nintendo Switch (normalmente IL2CPP y APIs de Horizon/NVN),")
    print("no la copia de PC (Steam/Epic). Ver docs/knowledge/switch-nsp.md.")
    print("=" * 72)


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description="Inspecciona NSP de Nintendo Switch (solo metadatos).")
    ap.add_argument("path", help="Carpeta que contiene los .nsp o ruta a un .nsp concreto")
    ap.add_argument("--json", metavar="ARCHIVO", help="Escribe el informe en JSON")
    args = ap.parse_args(argv)

    nsps = find_nsps(args.path)
    reports = [inspect_nsp(p) for p in nsps]
    print_report(reports, args.path)

    if os.path.isdir(args.path):
        keys_dir = os.path.join(args.path, "Keys")
        if os.path.isdir(keys_dir):
            print("Aviso: la carpeta contiene 'Keys/'. No se lee ni se incluye en el informe.")
            print("       Nunca subas claves (prod.keys/title.keys) ni archivos del juego al repositorio.")
        data_dirs = glob.glob(os.path.join(args.path, "*_Data", "Managed"))
        if data_dirs:
            print("También parece haber una copia de PC (*_Data/Managed). Usa tools/inspect_game.py.")

    if args.json:
        with open(args.json, "w", encoding="utf-8") as fh:
            json.dump({"source": "nsp", "packages": reports}, fh, indent=2, ensure_ascii=False)
            fh.write("\n")
        print(f"Informe JSON escrito en: {args.json}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
