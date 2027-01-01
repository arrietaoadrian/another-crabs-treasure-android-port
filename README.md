# Another Crab's Treasure: Android Port (no oficial)

Port nativo para Android (arm64) de **Another Crab's Treasure**, construido a partir de **tu propia copia de PC (Steam o Epic Games Store)** del juego.

> **Estado: Fase 0 completada (investigación del juego); empezando Fase 1 (spikes).** Todavía no hay APK ni convertidor. Este repositorio contiene solo código y documentación propios: ningún archivo, código, arte, sonido ni otro contenido del juego. Necesitas poseer el juego (Steam o Epic Games Store) para usar el port.

Inspirado en la arquitectura y lecciones de [Ori BF Port](https://github.com/Deez-coder/ori-blind-forest-android-port) (GPL-3.0-or-later), pero adaptado a un juego mucho más moderno.

## Objetivo

- Ejecutar el juego original en Android arm64 usando los archivos de tu copia de PC (Steam o Epic Games Store).
- Conversión **en el propio móvil**, sin PC (norte del proyecto, igual que en Ori BF Port).
- Lanzador propio, controles táctiles y soporte de mando, opciones gráficas y de rendimiento.
- El repositorio publica **solo código propio**; la app nunca incluye contenido del juego.

## Diferencias clave con Ori and the Blind Forest

| Aspecto | Ori DE (referencia) | Another Crab's Treasure |
| --- | --- | --- |
| Motor | Unity 5.3.2 (2015) | Unity 2020.3.49f1 LTS (confirmado) |
| Backend de scripts | Mono (`Assembly-CSharp.dll`) | Mono (`Assembly-CSharp.dll`) |
| Assets | Formato Unity 5.3, sin type trees | Serializados clásicos Unity 2020.3 (83 niveles, 0 bundles) |
| Shaders | DXBC D3D11 → GLSL ES traducidos a mano | Shaders modernos de Unity; falta inventariar |
| Audio | AudioClip/FSB5 de Unity | **FMOD Studio** (bancos `.bank`) |
| Input | Unity legacy + XInput | **Rewired** |
| Juego | 2.5D | 3D (soulslike), mucho más pesado |
| Tamaño | ~11 GB | ~7,9 GB instalado (Epic `2.0.000.4.7`) |

Que el juego use Unity 2020.3.49f1 LTS con backend Mono simplifica la parte de assets y código (misma versión disponible para Android y soportada por HybridCLR), pero aparecen retos nuevos: **FMOD** (un único banco `Master Bank.bank`), **Rewired**, shaders de Built-in RP y el rendimiento 3D en móvil.

## Documentación

- [`docs/STATUS.md`](docs/STATUS.md) — estado actual y próximos pasos.
- [`docs/PLAN.md`](docs/PLAN.md) — hoja de ruta por fases.
- [`docs/DECISIONS.md`](docs/DECISIONS.md) — decisiones de arquitectura.
- [`docs/knowledge/the-game.md`](docs/knowledge/the-game.md) — lo que sabemos del juego (verificado y por verificar).
- [`docs/guides/setup.md`](docs/guides/setup.md) — entorno de desarrollo y primer paso.
- [`docs/guides/descargar-copia-pc.md`](docs/guides/descargar-copia-pc.md) — cómo descargar tu copia de PC de Epic en el móvil (o PC) con Legendary, el mismo flujo de Epic que usa GameNative.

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

La ruta de port planificada usa la **copia de PC para Windows**, ya sea de Steam o de Epic Games Store (`AnotherCrabsTreasure_Data/Managed/Assembly-CSharp.dll`, backend Mono). La build de Epic inspeccionada (`2.0.000.4.7`) usa Unity **2020.3.49f1**, Mono, y trae **Steamworks y Epic Online Services (EOS) a la vez**; ambos se neutralizarán en el port. La versión de **Nintendo Switch** (`.nsp` con claves) es IL2CPP + APIs de Horizon/NVN y no sirve como entrada directa; ver [`docs/knowledge/switch-nsp.md`](docs/knowledge/switch-nsp.md).

## Requisitos previstos (a confirmar)

- Móvil Android arm64, Android 8.0+ (probablemente mucho más moderno para rendimiento), GPU Vulkan / GLES 3.1, 8 GB de RAM recomendados.
- Copia propia de PC de *Another Crab's Treasure* (Steam o Epic Games Store; carpeta con `AnotherCrabsTreasure_Data`).
- Espacio libre suficiente: la copia de Epic ocupa ~7,9 GB instalada, más lo que necesite la conversión.
- Pendiente de confirmar en Fase 1 la compatibilidad de Unity 2020.3.49f1 con Android actual (páginas de 16 KB, targetSdk).

## Aviso legal

Proyecto fan no oficial. No está afiliado, respaldado ni patrocinado por Aggro Crab. *Another Crab's Treasure* y todo su contenido pertenecen a sus propietarios. Este repositorio no distribuye archivos del juego; compra el juego.

## Licencia

GNU General Public License v3.0 o posterior. Ver [`LICENSE`](LICENSE).
