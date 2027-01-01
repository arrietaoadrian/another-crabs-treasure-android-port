# Another Crab's Treasure: Android Port (no oficial)

Port nativo para Android (arm64) de **Another Crab's Treasure**, construido a partir de **tu propia copia de PC (Steam o Epic Games Store)** del juego.

> **Estado: investigación inicial / planificación (día 1).** Todavía no hay APK ni convertidor. Este repositorio contiene solo código y documentación propios: ningún archivo, código, arte, sonido ni otro contenido del juego. Necesitas poseer el juego en Steam para usar el port.

Inspirado en la arquitectura y lecciones de [Ori BF Port](https://github.com/Deez-coder/ori-blind-forest-android-port) (GPL-3.0-or-later), pero adaptado a un juego mucho más moderno.

## Objetivo

- Ejecutar el juego original en Android arm64 usando los archivos de tu copia de PC (Steam o Epic Games Store).
- Conversión **en el propio móvil**, sin PC (norte del proyecto, igual que en Ori BF Port).
- Lanzador propio, controles táctiles y soporte de mando, opciones gráficas y de rendimiento.
- El repositorio publica **solo código propio**; la app nunca incluye contenido del juego.

## Diferencias clave con Ori and the Blind Forest

| Aspecto | Ori DE (referencia) | Another Crab's Treasure |
| --- | --- | --- |
| Motor | Unity 5.3.2 (2015) | Unity moderno (2021.3 / 2022.3 LTS, por confirmar) |
| Backend de scripts | Mono (`Assembly-CSharp.dll`) | Mono (`Assembly-CSharp.dll`) |
| Assets | Formato Unity 5.3, sin type trees | Formato Unity moderno |
| Shaders | DXBC D3D11 → GLSL ES traducidos a mano | Shaders modernos de Unity; falta inventariar |
| Audio | AudioClip/FSB5 de Unity | **FMOD Studio** (bancos `.bank`) |
| Input | Unity legacy + XInput | **Rewired** |
| Juego | 2.5D | 3D (soulslike), mucho más pesado |
| Tamaño | ~11 GB | ~6 GB |

Que el juego ya use un Unity moderno y Mono simplifica mucho la parte de assets y código, pero aparecen retos nuevos: **FMOD**, **Rewired**, shaders modernos y el rendimiento 3D en móvil.

## Documentación

- [`docs/STATUS.md`](docs/STATUS.md) — estado actual y próximos pasos.
- [`docs/PLAN.md`](docs/PLAN.md) — hoja de ruta por fases.
- [`docs/DECISIONS.md`](docs/DECISIONS.md) — decisiones de arquitectura.
- [`docs/knowledge/the-game.md`](docs/knowledge/the-game.md) — lo que sabemos del juego (verificado y por verificar).
- [`docs/guides/setup.md`](docs/guides/setup.md) — entorno de desarrollo y primer paso.

## Herramientas

- [`tools/inspect_game.py`](tools/inspect_game.py) — escanea una copia de **PC (Steam/Epic)** del juego y genera un informe (versión de Unity, DLLs, bancos FMOD, assets, plugins). No modifica nada.

  ```sh
  python3 tools/inspect_game.py "/ruta/a/Another Crab's Treasure" --json informe.json
  ```

- [`tools/inspect_nsp.py`](tools/inspect_nsp.py) — lee solo los metadatos de paquetes **NSP de Nintendo Switch** (sin claves ni extracción). La versión de Switch no es la entrada prevista para el port; ver [`docs/knowledge/switch-nsp.md`](docs/knowledge/switch-nsp.md).

  ```sh
  python3 tools/inspect_nsp.py "/ruta/carpeta con los NSP" --json informe_nsp.json
  ```

## Copia del juego: PC (Steam/Epic) frente a Switch

La ruta de port planificada usa la **copia de PC para Windows**, ya sea de Steam o de Epic Games Store (`AnotherCrabsTreasure_Data/Managed/Assembly-CSharp.dll`, backend Mono). La versión de Epic es una build de Windows válida; solo puede cambiar la capa de servicios (EOS/Steamworks), que se confirma con el inspector. La versión de **Nintendo Switch** (`.nsp` con claves) es IL2CPP + APIs de Horizon/NVN y no sirve como entrada directa; ver [`docs/knowledge/switch-nsp.md`](docs/knowledge/switch-nsp.md).

## Requisitos previstos (a confirmar)

- Móvil Android arm64, Android 8.0+ (probablemente mucho más moderno para rendimiento), GPU Vulkan / GLES 3.1, 8 GB de RAM recomendados.
- Copia propia de PC de *Another Crab's Treasure* (Steam o Epic Games Store; carpeta con `AnotherCrabsTreasure_Data`).
- Espacio libre suficiente para la copia del juego y la conversión.

## Aviso legal

Proyecto fan no oficial. No está afiliado, respaldado ni patrocinado por Aggro Crab. *Another Crab's Treasure* y todo su contenido pertenecen a sus propietarios. Este repositorio no distribuye archivos del juego; compra el juego.

## Licencia

GNU General Public License v3.0 o posterior. Ver [`LICENSE`](LICENSE).
