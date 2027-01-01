# Copia disponible: NSP de Nintendo Switch

**Fecha:** 2027-01-01
**Inspeccionado con:** `tools/inspect_nsp.py` (solo cabeceras PFS0 y XML de metadatos; sin claves, sin
descifrar y sin extraer contenido).

> **Importante:** esta es la versión de **Nintendo Switch**, no la copia de PC (Steam/Epic). No es la entrada
> prevista para la ruta de port planificada (ver `../DECISIONS.md` D3–D6). La copia de PC de Epic ya está
> descargada e inspeccionada en [`the-game.md`](the-game.md). Las claves (`Keys/`) y los NSP **nunca** deben
> subirse al repositorio ni compartirse.

## Archivos encontrados

En la carpeta del juego hay dos paquetes `.nsp` y una carpeta `Keys/Keys-23.5.0/` con `prod.keys` y
`title.keys` (no se leen, no se incluyen en informes y no deben publicarse).

| Paquete | Tipo | Title ID | Versión | Tamaño | Contenidos |
| --- | --- | --- | --- | --- | --- |
| Base (`...v65536[Base].nsp`) | Application | `0x0100a21017c42000` | 65536 (`0x10000`) | 221.0 MB | Program 220.3 MB, Control 465.5 KB, LegalInformation 174.0 KB, Meta 3.5 KB |
| Actualización (`...v655360[Up v2.0.001.6].nsp`) | Patch | `0x0100a21017c42800` | 655360 (`0xA0000`) | 1.7 GB | Program 1.7 GB (1,815,242,752 B), Control 853.5 KB, LegalInformation 161.5 KB, Meta 6.5 KB |

Datos de los CNMT (metadatos en claro):

- **Base**: `Type=Application`, `Id=0x0100a21017c42000`, `Version=65536`, `OriginalId=0x0100a21017c42800`,
  `RequiredSystemVersion=1207959602`, `KeyGenerationMin=17`.
- **Update**: `Type=Patch`, `Id=0x0100a21017c42800`, `Version=655360`, `OriginalId=0x0100a21017c42000`,
  `RequiredSystemVersion=1543569458`, `KeyGenerationMin=17`. El nombre del archivo lo etiqueta como
  `v2.0.001.6`.

Cabeceras NCA (leídas localmente con las claves del usuario, sin extraer datos):

| NCA | Contenido | Tamaño | SDK | Key generation | Rights ID |
| --- | --- | --- | --- | --- | --- |
| Base Program (`2b160e30...`) | Program | 231,030,784 B | 16.2.4.0 | 17 | `0100a21017c420000000000000000011` |
| Base Control (`7b724d34...`) | Control | 476,672 B | 16.2.4.0 | 17 | — |
| Update Program (`e7f46ad1...`) | Program | 1,815,242,752 B | 16.2.9.0 | 17 | `0100a21017c428000000000000000011` |

## Qué implica para el port

- Un NSP es un contenedor PFS0 con NCAs cifrados; no contiene una carpeta `AnotherCrabsTreasure_Data` ni
  `Managed/Assembly-CSharp.dll` como la versión de PC.
- Las builds retail de Unity para Switch usan **IL2CPP** y un ejecutable ARM64 nativo (`main` en ExeFS), con
  APIs de Horizon OS y gráficos **NVN**, además de audio/input específicos de la consola (FMOD y Rewired para
  Switch). Nada de eso funciona directamente en Android.
- La versión de PC (Steam o Epic Games Store) usa **Mono** (`Assembly-CSharp.dll` gestionado), que es lo que hace viable la ruta
  de port planificada (parchear IL + HybridCLR, assets modernos de Unity, etc.).
- La versión de Switch podría servir como fuente de assets si se extrae con herramientas de homebrew (en
  local), pero **no aporta el código C# gestionado** necesario para HybridCLR; habría que hacer ingeniería
  inversa del binario IL2CPP ARM64 y sustituir las capas de plataforma. Es una ruta mucho más costosa.

## Estado de la decisión

1. **Hecho:** se usa la copia de **PC** de **Epic Games Store** de *Another Crab's Treasure* (build
   `2.0.000.4.7`, Unity 2020.3.49f1 Mono); ver [`the-game.md`](the-game.md) y
   [`../guides/descargar-copia-pc.md`](../guides/descargar-copia-pc.md).
2. Si algún día solo se dispusiera de la copia de Switch, habría que replantear el proyecto como
   investigación (extracción local del RomFS, versión de Unity, viabilidad de reutilizar assets) antes de
   prometer un port jugable. No es la ruta actual.

## Seguridad y legal

- No subir `prod.keys`, `title.keys`, `.nsp`, `.nca`, `.tik` ni contenido extraído.
- Este documento solo contiene metadatos (IDs, tamaños, versiones) obtenidos de los archivos del usuario.
