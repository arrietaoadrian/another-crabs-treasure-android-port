# Estado (empezar por aquí)

**Actualizado:** 2027-01-01

## Objetivo

Port nativo Android (arm64) de *Another Crab's Treasure* (PC: Steam/Epic, Aggro Crab, 2024): lanzador, controles táctiles,
mandos, opciones gráficas y conversión en el propio dispositivo a partir de la copia del juego del usuario.
Solo se publica código propio.

## Dónde estamos

| Parte | Estado |
| --- | --- |
| Investigación del juego | Hecha a nivel de ecosistema de mods (versión **PC**): Unity **Mono**, FMOD, Rewired, Ink, Steamworks/Unity Services. Ver `knowledge/the-game.md`. |
| Copia del juego disponible | En la carpeta inspeccionada había **NSP de Nintendo Switch** (base 1.0 + update 2.0.001.6; ver `knowledge/switch-nsp.md`). El usuario tiene además **copia de Epic Games Store (PC Windows)**, que sí sirve para la ruta planificada. **Pendiente:** copiarla al teléfono y ejecutar `tools/inspect_game.py`. |
| Versión exacta de Unity | **Por confirmar** con los archivos de la copia de Epic (`tools/inspect_game.py`). Probable 2021.3 o 2022.3 LTS. |
| Plataforma objetivo de los archivos | La copia de **Epic Games Store (PC Windows)** es la entrada válida (Unity **Mono**, como la de Steam). La de Switch es IL2CPP + NVN/Horizon y no sirve como entrada directa. |
| Convertidor | No empezado. |
| App / lanzador | No empezado. |
| Shaders | No empezado. Inventario pendiente. |
| Audio | No empezado. FMOD es el mayor riesgo. |
| Input / táctil | No empezado. Rewired es el punto de inyección probable. |
| Build reproducible | No empezado. |

## Próximos pasos (en orden)

0. **Usar la copia de Epic Games Store (PC Windows)**: el juego está en Epic (App `0b2f91f828b54f7baaabc88e7b288849`, namespace `5cc2b4fdaa2d4c5eaf54f5350083007c`) y esa build de Windows sirve para la ruta Mono + HybridCLR.
   Copiar la carpeta instalada del juego al teléfono (o ejecutar el inspector en el PC) y continuar con el paso 1.
1. **Inspección del juego (PC)**: con la copia de Epic (o Steam), ejecutar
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

- **Servicios de Epic**: la build de Epic puede usar Epic Online Services (EOS) en lugar de o junto a Steamworks;
  hay que confirmarlo con el inspector y añadir el stub offline correspondiente.
- **Copia de Switch**: los NSP de Switch no sirven como entrada (IL2CPP + NVN); solo la copia de PC es válida.
- **FMOD Studio**: el juego depende de `fmod.dll`/`fmodstudio.dll` de Windows, que no existen en Android y no se
  pueden publicar. Hay que puentear la capa FMOD o decodificar los bancos.
- **Rewired**: plugin de input con librerías nativas por plataforma; hay que puentearlo o sustituirlo.
- **Shaders**: los shaders modernos compilados pueden venir solo en bytecode D3D11; habrá que traducirlos o
  recompilarlos. El juego tiene post-procesado (PostProcessing v2, SC Post Effects) y Amplify Impostors.
- **Rendimiento 3D**: requisitos de PC (GTX 970) muy por encima de un móvil de gama media; el objetivo realista
  es gama alta (Snapdragon 8 Gen 2 / equivalente) y 30–60 fps adaptativos.
- **Tamaño/memoria**: ~6 GB de juego; la conversión en dispositivo necesita espacio y RAM.
- **Servicios**: Unity Services (Analytics/Purchasing), Steamworks y/o Epic Online Services deben quedar offline sin romper el arranque.

## Preguntas abiertas

- ¿Versión exacta de Unity y API gráfica usada en Windows?
- ¿Los shaders del juego están como ShaderLab+bytecode en los assets, o solo como bytecode?
- ¿FMOD usa un único banco multiplataforma o bancos por plataforma? ¿Formato FSB5/Vorbis?
- ¿Rewired incluye algún backend Android o habrá que interceptar `Rewired_Core`?
- ¿El juego tiene algún antitamper/DRM? (Steamworks/Epic, por confirmar).
- ¿La build de Epic incluye Steamworks, EOS o ambos?
- ¿ Los saves `.crab` son compatibles entre PC y el port?

## Cómo ayudar

- Ejecuta `tools/inspect_game.py` y comparte el informe.
- Abre issues con datos verificados del juego (sin subir archivos del juego).
