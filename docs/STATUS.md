# Estado (empezar por aquí)

**Actualizado:** 2027-01-01

## Objetivo

Port nativo Android (arm64) de *Another Crab's Treasure* (PC: Steam/Epic, Aggro Crab, 2024): lanzador, controles táctiles,
mandos, opciones gráficas y conversión en el propio dispositivo a partir de la copia del juego del usuario.
Solo se publica código propio.

## Dónde estamos

| Parte | Estado |
| --- | --- |
| Investigación del juego | **Hecha** con la copia de PC de **Epic Games Store** (build `2.0.000.4.7`): Unity **2020.3.49f1**, backend **Mono**, 166 DLLs gestionadas, FMOD, Rewired, Steamworks + EOS + Unity Services. Ver `knowledge/the-game.md`. |
| Copia del juego disponible | **PC / Epic Games Store descargada en el móvil** con Legendary (mismo flujo OAuth + manifiestos + chunks que GameNative; guía en `guides/descargar-copia-pc.md`) e inspeccionada. 530 archivos, 8.023 chunks, ~3,2 GiB de descarga y **8.426.356.588 B (~7,9 GB)** instalados. También hay dos NSP de Switch solo como metadatos (`knowledge/switch-nsp.md`). |
| Versión exacta de Unity | **2020.3.49f1** confirmada en `globalgamemanagers` y `UnityPlayer.dll`. Serie 2020.3.x soportada por HybridCLR. |
| Plataforma de los archivos | La copia de **Epic (PC Windows)** es la entrada válida (Unity Mono). La de Switch es IL2CPP + NVN/Horizon y no sirve como entrada directa. |
| Convertidor | No empezado. Confirmado que los assets son archivos serializados clásicos (83 `levelN`, 83 `sharedassets`, 142 `.resS`, 0 bundles). |
| App / lanzador | No empezado. |
| Shaders | No empezado. Sin DLLs de URP/HDRP: todo apunta a **Built-in RP** + PostProcessing v2 + SC Post Effects + Amplify Impostors. Inventario pendiente. |
| Audio | No empezado. FMOD es el mayor riesgo. Confirmado: un par de bancos `Master Bank.bank` (327,5 MiB) + `Master Bank.strings.bank`, sin bancos por plataforma. |
| Input / táctil | No empezado. Rewired es el punto de inyección probable; la copia PC solo trae backends Windows. |
| Build reproducible | No empezado. |

## Próximos pasos (en orden)

**Fase 0 completada** con el informe de `tools/inspect_game.py` y `knowledge/the-game.md`. Ahora, Fase 1
(spikes de viabilidad):

1. **Toolchain Android con Unity 2020.3.49f1**: confirmar que hay módulo Android/IL2CPP arm64 y HybridCLR
   funcional; comprobar targetSdk/Android moderno y páginas de 16 KB. Plan B si bloquea: evaluar host
   2022.3 LTS y conversión de assets (D3).
2. **Spike de assets**: cargar un `Texture2D`/`Mesh`/prefab convertido en Unity 2020.3.49f1 en Android;
   revisar formatos de textura originales y estrategia de recompresión (ASTC/ETC2).
3. **Spike de código**: cargar `Assembly-CSharp.dll` parcheado con Mono.Cecil mediante HybridCLR y arrancar
   una escena mínima.
4. **Inventario de shaders** (D10): confirmar Built-in RP, API gráfica de Windows y si los assets guardan
   ShaderLab o solo bytecode; contar shaders/variantes y los de post-procesado/impostores.
5. **FMOD** (D5): identificar códec del banco, decidir shim/decodificación/runtime del jugador.
6. **Rewired** (D6): confirmar si `Rewired_Core.dll` permite backend Android o hay que interceptarlo.
7. **Primer arranque real** en el móvil y neutralización de Steamworks/EOS/Unity Services/Purchasing.

## Riesgos principales

- **Toolchain antiguo**: Unity 2020.3.49f1 es anterior a Android 14/15; verificar SDK objetivo, Gradle/NDK y
  compatibilidad con dispositivos con páginas de 16 KB. Puede obligar a subir el host a 2022.3 LTS (D3).
- **Servicios**: la build de Epic trae **EOS** (`com.playeveryware.eos*.dll`, `EOSSDK-Win64-Shipping.dll`),
  **Steamworks**, Unity Services y Purchasing. Todos deben quedar offline sin romper el arranque (D7).
  `EOSBootstrapper.exe` lanza el ejecutable real; no parece DRM, pero conviene confirmar si hace alguna
  comprobación de propiedad.
- **FMOD Studio**: el juego depende de `fmodstudio.dll`/`resonanceaudio.dll` de Windows, que no existen en
  Android y no se pueden publicar. Hay que puentear la capa FMOD o decodificar los bancos (D5).
- **Rewired**: plugin de input con librerías nativas por plataforma; hay que puentearlo o sustituirlo (D6).
- **Shaders**: Built-in RP con post-procesado (PostProcessing v2, SC Post Effects) y Amplify Impostors;
  falta ver si se pueden recompilar desde ShaderLab o hay que traducir bytecode D3D11.
- **Rendimiento 3D**: requisitos de PC (GTX 970) muy por encima de un móvil de gama media; el objetivo realista
  es gama alta (Snapdragon 8 Gen 2 / equivalente) y 30–60 fps adaptativos.
- **Tamaño/memoria**: ~7,9 GB instalados en PC; la copia en el móvil más la conversión necesitan espacio y RAM.
- **Guardado**: `.crab` en `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure`; compatibilidad
  con Android por confirmar.

## Preguntas abiertas

- ¿API gráfica exacta usada en Windows (previsiblemente D3D11) y shaders en ShaderLab o solo bytecode?
- ¿Códec interno de `Master Bank.bank` (FSB5/Vorbis/FADPCM) y si se puede decodificar sin FMOD?
- ¿Rewired incluye backend Android o hay que interceptar `Rewired_Core`?
- ¿`EOSBootstrapper.exe` hace alguna comprobación de propiedad o es solo un lanzador?
- ¿Los saves `.crab` son compatibles entre PC y el port?
- ¿Unity 2020.3.49f1 + HybridCLR genera un APK válido para Android actual?

## Cómo ayudar

- Ejecuta `tools/inspect_game.py` sobre tu copia legal y comparte el informe JSON (solo metadatos).
- Abre issues con datos verificados del juego (sin subir archivos del juego).
- Si tienes un móvil arm64 con Android, ayuda con los spikes de la Fase 1.
