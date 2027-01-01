# El juego: hechos verificados y por verificar

**Actualizado:** 2027-01-01, tras descargar e inspeccionar la copia de **Epic Games Store (PC Windows)** en el
teléfono con `tools/inspect_game.py`. Lo marcado como **[verificar]** sigue pendiente.

> **Copias disponibles:**
> - **PC / Epic Games Store** (la válida para el port): build `2.0.000.4.7`, instalada en Descargas y
>   analizada en esta página. Cómo obtenerla legalmente en el móvil: [`../guides/descargar-copia-pc.md`](../guides/descargar-copia-pc.md).
> - **Nintendo Switch**: dos NSP (base y actualización) solo inspeccionados a nivel de metadatos. Ver
>   [`switch-nsp.md`](switch-nsp.md). No sirven como entrada del port (IL2CPP + NVN/Horizon).

## Ficha

- **Nombre:** Another Crab's Treasure
- **Steam AppID:** 1887840
- **Epic Games Store:** App Name `0d81d900e1214163ae4e765c4d8fe913`, namespace
  `5cc2b4fdaa2d4c5eaf54f5350083007c` (cuenta del usuario, build Windows).
- **Desarrolladora / editora:** Aggro Crab
- **Lanzamiento:** 25 de abril de 2024
- **Plataformas:** Windows (Steam y Epic Games Store), consolas; **no** tiene versión Linux/macOS en Steam.
- **Precio:** de pago.
- **Requisitos mínimos (Steam):** Windows 10+, CPU 2.5 GHz, 4 GB RAM, GPU GTX 970 o equivalente, DirectX 10,
  6 GB de disco.
- **Reviews en Steam:** ~17.300 (a la fecha de consulta).
- **Ejecutable:** `AnotherCrabsTreasure.exe` (la entrada de Epic en el manifiesto es `EOSBootstrapper.exe`,
  un lanzador que ejecuta `AnotherCrabsTreasure.exe`).
- **Carpeta de datos:** `AnotherCrabsTreasure_Data`
- **Build inspeccionada (Epic):** `2.0.000.4.7`, manifiesto versión 21, 530 archivos y 8.023 chunks.
- **Tamaño:** descarga comprimida ~3,2 GiB; instalado **8.426.356.588 bytes (~7,9 GB / 7,85 GiB)**.
  La carpeta `_Data` ocupa 7,8 GB y el resto son ejecutables, `MonoBleedingEdge` y `UnityPlayer.dll`.

## Motor y scripting

- **Unity 2020.3.49f1 LTS**, confirmado en `globalgamemanagers` y `UnityPlayer.dll`.
- **Backend Mono**, no IL2CPP: `AnotherCrabsTreasure_Data/Managed/` contiene **166 DLLs** (32,2 MB en total),
  incluidas `Assembly-CSharp.dll` y `Assembly-CSharp-firstpass.dll`; no hay artefactos `il2cpp_data` ni
  `GameAssembly.dll`. Los mods usan **BepInEx 5 (rama Unity Mono)**.
- `RuntimeInitializeOnLoads.json` (3,6 KB) y `ScriptingAssemblies.json` (5,0 KB) están presentes.
- HybridCLR declara soporte para la serie **2020.3.x**, así que la versión exacta del juego es compatible
  con la estrategia de host IL2CPP + HybridCLR (ver D3).
- Los datos públicos de mods (`GameLibs` 1.0.103.3) corresponden a una versión anterior; esta build de Epic
  es `2.0.000.4.7`. La fuente de verdad del código es el `Assembly-CSharp.dll` de la copia del jugador.
- Modding confirmado por la comunidad:
  - `insomniac-eeper/AnotherCrabsTreasure.GameLibs`: DLLs "stripped and publicized" (Unity Game Libs NuGet).
  - `insomniac-eeper/AnotherCrabsTreasureTwitchIntegration` (BepInEx 5, Harmony).
  - `YukkuriC/CrabTweaks` (BepInEx 5, Harmony).
  - `Fcornaire/ACTBossesRespawner` (BepInEx 5, probado en 1.0.102.5).
  - `Jarlyk/ACT.AutoSplitter`, `thmrow/CrabSaveManager`, `growaleaf/another-crabs-treasure-stat-planner`.

## Ensamblados gestionados destacados (`Managed/`)

Verificados en la build de Epic:

| Área | Ensamblados |
| --- | --- |
| Juego | `Assembly-CSharp.dll`, `Assembly-CSharp-firstpass.dll`, `AggroCrab.TestingShims.dll` |
| Audio | `FMODUnity.dll`, `FMODUnityResonance.dll` |
| Input | `Rewired_Core.dll`, `Rewired_Windows.dll` |
| Narrativa | `Ink-Libraries.dll` (Ink de inkle) |
| Animación / escena | `DOTween.dll`, `DOTweenPro.dll`, `DemiLib.dll`, `Dreamteck.Splines.dll`, `Dreamteck.Utilities.dll`, `Cinemachine.dll`, `Unity.Timeline.dll`, `Unity.Animation.Rigging.dll` |
| Render / shaders | `Unity.Postprocessing.Runtime.dll`, `sc.posteffects.runtime.dll` (SC Post Effects), `AmplifyImpostors.dll`, `Unity.Polybrush.dll`, `Unity.ProBuilder*.dll` |
| UI / texto | `UnityEngine.UI.dll`, `Unity.TextMeshPro.dll` |
| Servicios / red | `com.rlabrecque.steamworks.net.dll`, `com.playeveryware.eos.dll`, `com.playeveryware.eos.core.dll`, `com.Epic.OnlineServices.dll`, `Unity.Services.*.dll`, `UnityEngine.Purchasing*.dll`, `Purchasing.Common.dll` |
| Utilidades | `Newtonsoft.Json.dll`, `Unity.Mathematics.dll`, `Unity.Burst.dll`, `NaughtyAttributes.Core.dll`, `AIToASE.dll`, `Unity.MemoryProfiler.dll`, `Unity.Recorder.dll`, `Autodesk.Fbx.dll` |

Implicaciones:
- **FMOD** es el sistema de audio (no AudioClips de Unity). Ver D5.
- **Rewired** es el sistema de input. No usa el Input System nuevo ni el legacy directamente.
- **Ink** es C# puro; sin problema previsible.
- La build de Epic incluye **Steamworks y Epic Online Services (EOS) a la vez**, además de Unity Services y
  Purchasing; todo eso debe quedar offline o con stubs (D7).

## Plugins nativos (`Plugins/x86_64/`)

Inventario completo observado:

| Plugin | Tamaño | Notas |
| --- | --- | --- |
| `EOSSDK-Win64-Shipping.dll` | 18,6 MB | SDK nativo de Epic Online Services |
| `fmodstudio.dll` | 3,0 MB | runtime FMOD Studio |
| `resonanceaudio.dll` | 797,5 KB | audio espacial de Google Resonance |
| `xaudio2_9redist.dll` | 827,6 KB | XAudio2 redistribuible |
| `GfxPluginNativeRender-x64.dll` | 576,0 KB | plugin gráfico nativo |
| `lib_burst_generated.dll` | 335,0 KB | Burst |
| `steam_api64.dll` | 291,9 KB | Steamworks nativo |
| `Rewired_WindowsGamingInput.dll` | 149,5 KB | Rewired (Windows.Gaming.Input) |
| `DynamicLibraryLoaderHelper-x64.dll` | 134,0 KB | carga de librerías dinámicas |
| `Rewired_DirectInput.dll` | 12,5 KB | Rewired (DirectInput) |
| `lib_burst_generated.txt` | 51,6 KB | texto auxiliar de Burst |

No hay plugins Android en la copia de PC. Los únicos contenedores de audio son bancos FMOD (ver abajo).

## Audio (FMOD)

Verificado:

- `StreamingAssets/` tiene **10 archivos** (343.494.692 bytes en total):
  - `Master Bank.bank` (343.381.952 bytes / 327,5 MiB): único banco principal.
  - `Master Bank.strings.bank` (105.222 bytes): tabla de nombres de eventos.
  - 8 JSON pequeños de configuración de EOS (incluido `eos_android_config.json`) y
    `UnityServicesProjectConfiguration.json`.
- No hay bancos separados por plataforma (ni Android, ni Linux, etc.) en esta copia.
- Nativos: `fmodstudio.dll`, `resonanceaudio.dll` y `xaudio2_9redist.dll`; no se distribuye `fmod.dll`
  suelto, pero el runtime de FMOD Studio está.

**[verificar]** códec interno de los bancos (previsiblemente FSB5/Vorbis o FADPCM), si un mismo banco sirve
para Android y si el formato permite decodificación offline con herramientas propias. Estrategia en D5.

## Input (Rewired)

- `Rewired_Core.dll` + `Rewired_Windows.dll`.
- Nativos de Rewired en la copia PC: `Rewired_DirectInput.dll` y `Rewired_WindowsGamingInput.dll`.
- Steam indica "Full controller support", "Gamepad Recommended", soporte DualShock/DualSense.
- **[verificar]** si `Rewired_Core.dll` trae backend Android o si habrá que interceptar en la capa `Rewired_Core`
  para alimentar un pad virtual (D6).

## Guardado

- Ruta en PC (según README de ACTBossesRespawner):
  `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure`
- Archivos de guardado con extensión `.crab`; parece haber 3 carpetas/ranuras.
- El título soporta guardado en la nube (Epic/Steam).
- **[verificar]** estructura exacta y compatibilidad con el port.

## Assets, shaders y render

Verificado:

- **83 niveles** (`level0`…), **83 `sharedassets*.assets`**, **142 archivos `.resS`**, **0 AssetBundles**.
  Son archivos serializados clásicos de Unity, no Addressables.
- Tamaños destacados:
  - `resources.assets.resS`: 1,2 GB.
  - `resources.assets`: 182,7 MB.
  - `resources.resource`: 325,4 MB (dentro de `_Data`, fuera de `Resources/`).
  - `sharedassets3.assets` + `.resS`: 162,1 MB + 803,2 MB.
  - `sharedassets18.assets.resS`: 552,4 MB; `sharedassets24.assets.resS`: 281,8 MB; `sharedassets51.assets.resS`: 248,1 MB.
  - Los `.resS` suman 5,1 GB y los `.assets` 1,0 GB.
- `Resources/` contiene `unity default resources` y `unity_builtin_extra` (recursos integrados estándar).
- No hay DLLs de URP (`Unity.RenderPipelines.Universal.Runtime.dll`) ni de HDRP. Todo apunta a
  **Built-in Render Pipeline** con PostProcessing v2, SC Post Effects y Amplify Impostors.
- **[verificar]** API gráfica exacta de Windows (previsiblemente D3D11) y si los shaders conservan ShaderLab
  o solo bytecode por plataforma; ver D10.

## Servicios online, DRM y lanzador

- `EOSBootstrapper.exe` es la entrada que declara Epic en el manifiesto; su `.ini` apunta a
  `AnotherCrabsTreasure.exe` y no es un DRM de terceros. El juego arranca desde `AnotherCrabsTreasure.exe`.
- La build de Epic contiene **EOS** (`EOSSDK-Win64-Shipping.dll`, `com.playeveryware.eos*.dll`,
  `com.Epic.OnlineServices.dll`) y **Steamworks** (`steam_api64.dll`, `com.rlabrecque.steamworks.net.dll`).
- `StreamingAssets/EOS/` incluye configuración de EOS para Windows, Android, iOS, Linux, macOS, Steam y
  producto. Son datos de configuración del juego; no se copian al repositorio.
- No se ha observado Denuvo ni otro DRM adicional en los archivos **[verificar si el bootstrapper hace alguna
  comprobación de propiedad]**.
- Todos los servicios online deben neutralizarse para el port offline (D7); no se simula identidad de
  Steam/Epic.

## Otros datos

- El juego tiene actualizaciones post-lanzamiento ("Year of the Crab", opción de repetir jefes); el port debe
  tolerar distintas versiones o fijar una soportada. La build inspeccionada es `2.0.000.4.7`.
- El tamaño de instalación de PC (~7,9 GB) condiciona el espacio necesario en el móvil para la copia y la
  conversión.

## Fuentes

- Inspección local de la copia de Epic (`tools/inspect_game.py`; solo metadatos, sin contenido del juego).
- Steam Web API: `https://store.steampowered.com/api/appdetails?appids=1887840`
- Catálogo público de Epic Games Store (GraphQL `searchStore`, términos "Another Crab")
- `https://github.com/insomniac-eeper/AnotherCrabsTreasure.GameLibs`
- `https://github.com/insomniac-eeper/AnotherCrabsTreasureTwitchIntegration`
- `https://github.com/YukkuriC/CrabTweaks`
- `https://github.com/Fcornaire/ACTBossesRespawner`
- `https://github.com/Deez-coder/ori-blind-forest-android-port` (referencia de arquitectura)
