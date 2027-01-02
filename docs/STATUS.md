# Estado (empezar por aquí)

**Actualizado:** 2027-01-01

## Objetivo

Port nativo Android (arm64) de *Another Crab's Treasure* (PC: Steam/Epic, Aggro Crab, 2024): lanzador, controles táctiles,
mandos, opciones gráficas y conversión en el propio dispositivo a partir de la copia del juego del usuario.
Solo se publica código propio.

## Dónde estamos

| Parte | Estado |
| --- | --- |
| Investigación del juego | **Hecha** con la copia de PC de **Epic Games Store** (build `2.0.000.4.7`): Unity **2020.3.49f1**, backend **Mono**, D3D11, Linear, Input Manager clásico, 166 DLLs gestionadas, FMOD Studio 2.2.26, Rewired, Steamworks/EOS/Unity Services. Ver `knowledge/the-game.md`. |
| Análisis estático (móvil) | **Hecho**: inventario de shaders (261 objetos, 45.872 subprogramas, 100 % DXBC D3D11, 0 ShaderLab), banco FMOD (FSB5 Vorbis), EOS/Steam/Analytics, Rewired, guardado `.CRAB`/ajustes y texturas (2.892, mapas 8K). Detalle en `knowledge/analisis-estatico.md`. |
| Copia del juego disponible | **PC / Epic Games Store descargada en el móvil** con Legendary (mismo flujo OAuth + manifiestos + chunks que GameNative; guía en `guides/descargar-copia-pc.md`) e inspeccionada. 530 archivos, 8.023 chunks, ~3,2 GiB de descarga y **8.426.356.588 B (~7,9 GB)** instalados. También hay dos NSP de Switch solo como metadatos (`knowledge/switch-nsp.md`). |
| Versión exacta de Unity | **2020.3.49f1** confirmada en `globalgamemanagers` y `UnityPlayer.dll`. Serie 2020.3.x soportada por HybridCLR. |
| Plataforma de los archivos | La copia de **Epic (PC Windows)** es la entrada válida (Unity Mono). La de Switch es IL2CPP + NVN/Horizon y no sirve como entrada directa. |
| Entorno PC | **Preparado (2027-01-01):** Git + `gh`, repo clonado en `C:\dev\another-crabs-treasure-android-port`, copia del juego verificada en `C:\dev\games\Another Crab's Treasure PC`, Unity **2020.3.49f1** + Android Build Support en `C:\Program Files\Unity\Hub\Editor\2020.3.49f1`, licencia Unity Personal activa, HybridCLR **v8.15.0** instalado en el proyecto anfitrión. |
| Proyecto anfitrión (Fase 1) | **En curso, en dispositivo (SM-A366E, Android 17/API 37, Adreno 710, GLES3).** `host/` (Unity 2020.3.49f1, IL2CPP ARM64) con `ActHost` + `HotUpdate`: HybridCLR, **Kril** visible (malla+textura ASTC_6x6 con shader sustituto; quedan manchas moradas de atlas), audio FSB5/Vorbis, y **`Assembly-CSharp.dll` cargado (58 dependencias; `Pretitle`, `GameManager`, `EOSProjectManager` resueltos)**. Se instancia **`Pretitle` real** y ejecuta `Awake`/`Start` en el móvil: `EOSProjectManager.Login` registra `"EOS: no exchange code..."` y sigue offline; `UserSettings.InitSettings` funciona con `AudioManager.UpdateVolume` parcheado (evita `DllNotFoundException` de `fmodstudio`). Parches de spike aplicados: `Rewired.Utils.ExternalTools` (sin interfaz `IExternalTools`), `com.playeveryware.eos.core.dll` (Init/Awake/callbacks a `ret`) y `AudioManager.UpdateVolume` a `ret`. Spike Rewired: se instancia `Rewired.InputManager` real en Android (Rewired 1.1.49.2.U2020) sin crash nativo; avisa que falta el `DataFiles` (referencia serializada de la escena/prefab), así que hay que reconstruir/cargar la escena con esos datos o inyectar el `InputManager` configurado. **Export AssetRipper:** proyecto Unity 2020.3.49f1 de 13,1 GB con las 83 escenas y assets; compila tras corregir un `out` en `CurvySplineSegment.cs`. Intentar compilarlo entero como APK AOT falla en IL2CPP por `Rewired_Core` ofuscado (clase genérica sin método de interfaz) y `JsonUtility` de EOS; descartado como atajo. **AssetBundles de escenas:** `pretitlebundle` (1,2 MB) y `titlebundle` (168 MB) generados; el host carga `pretitlebundle` en el móvil con `SceneManager.LoadScene` (`Assets/_Scenes/Pretitle.unity`), pero la pantalla sale negra y aparece `The referenced script on this Behaviour (Game Object 'Pretitle') is missing!` además de `NullReferenceException` en `TMPro.TMP_Text.GetStyle` (faltan scripts/Recursos TMP/shaders). Siguiente: resolver el enlace de scripts del bundle con HybridCLR (posible conflicto con el `Assembly-CSharp` AOT vacío del host), incluir Recursos/TMP y probar `Title`. |
| Convertidor | No empezado. Confirmado que los assets son archivos serializados clásicos (83 `levelN`, 83 `sharedassets`, 142 `.resS`, 0 bundles). |
| App / lanzador | No empezado. |
| Shaders | Inventariados; **Built-in RP**, 260 shaders únicos (59 `AggroCrab/*`), 45.872 subprogramas, todos **DXBC D3D11** y **0 con ShaderLab**. Spike Fase 1: shader sustituto propio `AggroCrab/PropShaderSimple` (Lambert+specular, CG/GLES) asignado a la malla/textura del juego y renderizado en SM-A366E. Pendiente: estrategia masiva de traducción/sustitución (D10) y comparar con el enfoque uber de Ori. |
| Audio | Codec identificado, reproductor no empezado. **FMOD Studio 2.2.26**; `Master Bank.bank` (327,5 MiB) = FEV 141 con un único **FSB5 Vorbis** (2.920 muestras); `FMODUnity.dll` solo enlaza `fmodstudio` (583 P/Invoke); 451 emisores y 36 listeners en escenas. |
| Input / táctil | No empezado. Rewired: 2.474 llamadas; `Rewired_Core` solo tiene P/Invoke SDL2 y clases `Platform_Fallback`/Android, pero **no hay librería nativa Android** en la copia PC; `activeInputHandler=0`. |
| Guardado y servicios | Analizados, sin implementar. 6 ranuras `Save1..6/SaveFile_N.CRAB` JSON + `.bak`; ruta real `persistentDataPath + "/" + GetProductUserId()` (null offline → doble barra); `UserSettings.userSettings` y `ControlMapping.userSettings`; EOS se crea en runtime en `Pretitle` (level0) y falla su init nativa en Android; Steamworks es stub; Analytics tiene 9 llamadas neutralizables. |
| Build reproducible | No empezado. |

## Próximos pasos (en orden)

**Fase 0 completada** con el informe de `tools/inspect_game.py`, `knowledge/the-game.md` y el análisis
estático del móvil (`knowledge/analisis-estatico.md`). Ahora, Fase 1 (spikes de viabilidad) en PC/dispositivo:

1. **Toolchain Android con Unity 2020.3.49f1**: ✅ **validado en dispositivo** (SM-A366E, Android 17/API 37,
   Adreno 710, GLES3, Linear): APK IL2CPP ARM64 con HybridCLR 8.15.0 cargando `HotUpdate.dll.bytes` por
   `Assembly.Load` desde `StreamingAssets` (vía `UnityWebRequest` en APK) y renderizando a ~120 fps. La página
   del dispositivo es de 4096 B; falta probar en un dispositivo con páginas de 16 KB.
2. **Spike de código y arranque**: cargar `Assembly-CSharp.dll` parcheado con Mono.Cecil mediante HybridCLR;
   validar `Pretitle` (level0) con el shim de EOS (que `EOSManager.Awake` no aborte el arranque y que la ruta
   de guardado quede estable) y neutralizar Analytics. (Antes: validar `HotUpdate.dll` en el spike actual.)
3. **Spike de shaders** (D10): probar traducción DXBC→GLSL ES/SPIR-V o sustitución con un `AggroCrab/*` y un
   `Standard` en el móvil.
4. **Spike de Rewired** (D6): comprobar si `Platform_Fallback`/`UnityEngine.Input` funciona en Android sin la
   librería nativa o si hace falta shim de `ReInput`/`Player` y overlay táctil.
5. **Spike de audio** (D5): decodificar FSB5/Vorbis del banco y reproducir con `AudioSource`; medir esfuerzo
   del shim de eventos; opción de runtime FMOD Studio Android 2.2.26 aportado por el jugador.
6. **Spike de assets**: cargar `Texture2D`/`Mesh`/prefab convertidos en Unity 2020.3.49f1 en Android; validar
   recompresión DXT1/DXT5/BC7 → ASTC/ETC2 y política para mapas 8192².
7. **Primer arranque real** en el móvil.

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
- **Shaders (crítico)**: 260 shaders únicos, todos DXBC D3D11 y sin ShaderLab; 59 son `AggroCrab/*`
  (114,9 MB de bytecode). Obliga a traducir o sustituir; la mayor inversión técnica.
- **Rewired (crítico)**: sin librería nativa Android en la copia PC; 2.474 llamadas y 5 componentes en
  escenas; hay que validar `Platform_Fallback` o shim/overlay táctil.
- **EOS/ruta de guardado (alto)**: `EOSManager.Awake` enlaza con `EOSSDK-Win64-Shipping` (falla en Android);
  `get_persistentDataPath()` depende de `GetProductUserId()` y `ProductUserId.ToString()` es nativo. El shim
  debe evitar la init nativa y fijar una ruta/ID estable sin romper `Pretitle`.
- **FMOD Studio (alto)**: banco único FEV 141 con FSB5 Vorbis de 332 MB; `FMODUnity` solo enlaza con
  `fmodstudio` 2.2.26 (Windows). Decidir decodificador propio, runtime Android aportado por el jugador o
  silencio inicial.
- **Memoria/texturas (alto)**: 3 mapas 8192², uno 6144², dos ~5K y 16 texturas 4096²; 2.892 texturas en total.
- **Rendimiento 3D**: requisitos de PC (GTX 970) muy por encima de un móvil de gama media; el objetivo realista
  es gama alta (Snapdragon 8 Gen 2 / equivalente) y 30–60 fps adaptativos.
- **Tamaño/memoria**: ~7,9 GB instalados en PC; la copia en el móvil más la conversión necesitan espacio y RAM.

## Preguntas abiertas

- ~~¿API gráfica exacta usada en Windows y shaders en ShaderLab o solo bytecode?~~ **Resuelto:** solo D3D11,
  todo DXBC, 0 ShaderLab.
- ~~¿Códec interno de `Master Bank.bank`?~~ **Resuelto:** FEV 141 con un FSB5 Vorbis (2.920 muestras).
  Queda si se puede decodificar sin FMOD con calidad y coste aceptables.
- ¿`Rewired_Core.dll` arranca en Android con `Platform_Fallback` sin librería nativa, o hay que shimear
  `ReInput`/`Player`?
- ¿La excepción de `EOSManager.Awake` por ausencia de `EOSSDK-Win64-Shipping` aborta `Pretitle` en Android?
- ¿`EOSBootstrapper.exe` hace alguna comprobación de propiedad o es solo un lanzador?
- ¿Los saves `.crab` de PC son compatibles con el port (formato JSON confirmado)?
- ¿Unity 2020.3.49f1 + HybridCLR genera un APK válido para Android actual?

## Cómo ayudar

- Ejecuta `tools/inspect_game.py` sobre tu copia legal y comparte el informe JSON (solo metadatos).
- Abre issues con datos verificados del juego (sin subir archivos del juego).
- Si tienes un móvil arm64 con Android, ayuda con los spikes de la Fase 1.
