# Estado (empezar por aquí)

**Actualizado:** 2027-01-01

## Objetivo

Port nativo Android (arm64) de *Another Crab's Treasure* (Steam, Aggro Crab, 2024): lanzador, controles táctiles,
mandos, opciones gráficas y conversión en el propio dispositivo a partir de la copia del juego del usuario.
Solo se publica código propio.

## Dónde estamos

| Parte | Estado |
| --- | --- |
| Investigación del juego | Hecha a nivel de ecosistema de mods (versión **PC/Steam**): Unity **Mono**, FMOD, Rewired, Ink, Steamworks, Unity Services. Ver `knowledge/the-game.md`. |
| Copia del juego disponible | **Es la versión de Nintendo Switch (NSP)**, no la de Steam PC. Base 1.0 (221 MB) + update 2.0.001.6 (1.7 GB), inspeccionados solo a nivel de metadatos. Ver `knowledge/switch-nsp.md`. |
| Versión exacta de Unity | **Por confirmar** con los archivos de la versión PC (`tools/inspect_game.py`). Probable 2021.3 o 2022.3 LTS. |
| Plataforma objetivo de los archivos | **Bloqueada**: la ruta planificada necesita la copia de Steam PC (Mono). La de Switch es IL2CPP + NVN/Horizon y no sirve como entrada directa. |
| Convertidor | No empezado. |
| App / lanzador | No empezado. |
| Shaders | No empezado. Inventario pendiente. |
| Audio | No empezado. FMOD es el mayor riesgo. |
| Input / táctil | No empezado. Rewired es el punto de inyección probable. |
| Build reproducible | No empezado. |

## Próximos pasos (en orden)

0. **Conseguir la copia de Steam PC**: los archivos disponibles hoy son NSP de Switch (`knowledge/switch-nsp.md`).
   La arquitectura planificada (Mono + HybridCLR + assets modernos) se basa en la versión de PC.
   Si solo se va a disponer de la copia de Switch, hay que decidir si se replantea el proyecto como
   investigación (ver `switch-nsp.md`) antes de seguir.
1. **Inspección del juego (PC)**: con la copia de Steam, ejecutar
   `python3 tools/inspect_game.py "/ruta/Another Crab's Treasure" --json informe.json` y adjuntar el JSON
   (sin archivos del juego) en un issue. Confirmar: versión exacta de Unity, API gráfica, lista de DLLs,
   contenido de `StreamingAssets` (bancos FMOD, vídeos, datos), `Plugins/x86_64`, tipo de assets y tamaño.
2. **Confirmar hipótesis de arquitectura** (ver `DECISIONS.md` D3–D8) con un spike mínimo:
   - cargar un `Texture2D`/`Mesh`/prefab convertido en Unity 2022.3 en el móvil;
   - cargar `Assembly-CSharp.dll` parcheado con HybridCLR y arrancar una escena;
   - renderizar un shader del juego traducido.
3. **Inventario de shaders**: ¿Built-in RP, URP o HDRP? ¿Cuántos shaders y variantes? ¿Se pueden recompilar
   desde ShaderLab o hay que traducir DXBC?
4. **FMOD**: decidir estrategia (ver D5).
5. **Rewired**: decidir estrategia (ver D6).
6. **Primer arranque real**: bootstrap de escenas del juego en el móvil.

## Riesgos principales

- **Plataforma de los archivos**: la copia disponible es de Switch (NSP, IL2CPP). Sin la copia de Steam PC
  no se puede seguir la ruta Mono + HybridCLR. Portar desde el binario de Switch sería mucho más difícil.
- **FMOD Studio**: el juego depende de `fmod.dll`/`fmodstudio.dll` de Windows, que no existen en Android y no se
  pueden publicar. Hay que puentear la capa FMOD o decodificar los bancos.
- **Rewired**: plugin de input con librerías nativas por plataforma; hay que puentearlo o sustituirlo.
- **Shaders**: los shaders modernos compilados pueden venir solo en bytecode D3D11; habrá que traducirlos o
  recompilarlos. El juego tiene post-procesado (PostProcessing v2, SC Post Effects) y Amplify Impostors.
- **Rendimiento 3D**: requisitos de PC (GTX 970) muy por encima de un móvil de gama media; el objetivo realista
  es gama alta (Snapdragon 8 Gen 2 / equivalente) y 30–60 fps adaptativos.
- **Tamaño/memoria**: ~6 GB de juego; la conversión en dispositivo necesita espacio y RAM.
- **Servicios**: Unity Services (Analytics/Purchasing) y Steamworks deben quedar offline sin romper el arranque.

## Preguntas abiertas

- ¿Versión exacta de Unity y API gráfica usada en Windows?
- ¿Los shaders del juego están como ShaderLab+bytecode en los assets, o solo como bytecode?
- ¿FMOD usa un único banco multiplataforma o bancos por plataforma? ¿Formato FSB5/Vorbis?
- ¿Rewired incluye algún backend Android o habrá que interceptar `Rewired_Core`?
- ¿El juego tiene algún antitamper/DRM? (Steam solamente, en principio).
- ¿ Los saves `.crab` son compatibles entre PC y el port?

## Cómo ayudar

- Ejecuta `tools/inspect_game.py` y comparte el informe.
- Abre issues con datos verificados del juego (sin subir archivos del juego).
