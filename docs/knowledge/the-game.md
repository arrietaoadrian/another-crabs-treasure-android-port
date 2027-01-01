# El juego: hechos verificados y por verificar

**Actualizado:** 2027-01-01, tras descargar e inspeccionar la copia de **Epic Games Store (PC Windows)** en el
teléfono con `tools/inspect_game.py` y completar el análisis estático de assets, shaders y ensamblados
(detalle en [`analisis-estatico.md`](analisis-estatico.md)). Lo marcado como **[verificar]** sigue pendiente.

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
- `BuildSettings.m_GraphicsAPIs = [2]` → **solo D3D11** en PC; `m_ActiveColorSpace = 1` (**Linear**);
  `PlayerSettings.activeInputHandler = 0` (**Input Manager clásico**); splash de Unity desactivado.
- `Assembly-CSharp.dll`: 2.169 tipos, 15.477 métodos, 13.882 campos y 44 referencias.
  `Assembly-CSharp-firstpass.dll`: 1.128 tipos (DOTween, DOTweenPro, TextMeshPro, FinalIK, Curvy), sin
  referencias a servicios online.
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
- **Verificado por análisis estático:**
  - `Master Bank.bank` es un RIFF `FEV FMT` versión 141; su chunk `SND ` incrusta **un único FSB5**
    (versión 1, 2.920 muestras, modo `0xF` = **Vorbis**, 331.892.416 B de datos).
  - `fmodstudio.dll` es **FMOD Studio Runtime 2.2.26 (build 148250)**.
  - `FMODUnity.dll` declara 583 P/Invoke, todos contra el módulo `fmodstudio`; incluye
    `FMODUnity.PlatformAndroid`.
  - En escenas y assets hay **451 `StudioEventEmitter`** (55 archivos) y **36 `StudioListener`** (17 archivos).
- **[verificar]** si el banco FEV 141 es compatible con el runtime FMOD Android 2.2.26 (debería, al ser la
  misma versión) y viabilidad de un decodificador FSB5/Vorbis propio. Estrategia en D5.

## Input (Rewired)

- `Rewired_Core.dll` (1.293 tipos, 13.388 métodos) + `Rewired_Windows.dll` (740 tipos, ofuscado, solo Windows).
- Nativos de Rewired en la copia PC: `Rewired_DirectInput.dll` y `Rewired_WindowsGamingInput.dll`.
- Steam indica "Full controller support", "Gamepad Recommended", soporte DualShock/DualSense.
- **Verificado por análisis estático:**
  - El juego hace **2.474 llamadas a 735 métodos de Rewired**; `UserDataStore_CrabFile` (85 métodos)
    guarda los mapeos.
  - Componentes en escenas: `Rewired.InputManager` en `level1`, `level2`, `level3` y **dos** en `level31`;
    `RewiredEventSystem` y `RewiredStandaloneInputModule` en `level1`–`level3`.
  - `Rewired_Core.dll` solo tiene **55 P/Invoke con módulo `SDL2` / `libSDL2-2.0.so.0`**; incluye
    `Platform_Fallback`, `Platform_SDL2`, interfaces `IAndroidFallback*` y cadenas `Rewired_Android`,
    pero **no hay librería nativa Android de Rewired en la copia PC**.
  - Referencias a `UnityEngine.Input` con soporte táctil (`get_touchCount`, `get_touches`, `GetTouch`,
    `multiTouchEnabled`, `acceleration`), coherente con `activeInputHandler = 0`.
- **[verificar]** si `Rewired_Core.dll` funciona en Android con `Platform_Fallback`/`UnityEngine.Input` o si
  hay que interceptar `ReInput`/`Player` o aportar la librería nativa Android de Rewired (D6).

## Guardado

- Ruta en PC (según README de ACTBossesRespawner):
  `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure`
- Archivos de guardado con extensión `.crab`; parece haber 3 carpetas/ranuras.
- El título soporta guardado en la nube (Epic/Steam).
- **Verificado por análisis estático:**
  - 6 ranuras: `Save1`…`Save6/SaveFile_{slot}.CRAB`, con backups `.bak`. Formato JSON
    (`Newtonsoft.Json` + `JsonUtility`), con control de versión.
  - Ajustes en `UserSettings.userSettings` y mapeos de Rewired en `ControlMapping.userSettings`, ambos
    JSON en el mismo directorio.
  - `GameManager.get_persistentDataPath()` = `Application.persistentDataPath + "/" + EOSManager.Instance.GetProductUserId()`.
    Sin login EOS ese valor es `null` → ruta `{persistentDataPath}/` y saves en `.../files//Save1/...`
    (doble barra, funcional en Android/Linux).
  - `ProductUserId.ToString()` es nativo; un shim de EOS debe devolver un ID estable gestionado o
    parchear la ruta.
  - `SaveLoad.SaveGame` son no-ops vacíos; el guardado real pasa por `SaveData`.
  - Valores por defecto de `UserSettings`: 60 fps de tope, VSync y `maxFPS` a 0, calidad gráfica y de
    texturas a 0, post-procesado activo, 7 resoluciones base en los arrays estáticos.
- **[verificar]** compatibilidad real de los `.crab` de PC con el port y plan de import/export.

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
- No hay DLLs de URP (`Unity.RenderPipelines.Universal.Runtime.dll`) ni de HDRP: **Built-in Render Pipeline**
  confirmado con PostProcessing v2, SC Post Effects y Amplify Impostors.
- **Shaders (análisis estático de 85 archivos, incluido `globalgamemanagers.assets`):**
  - **261 objetos Shader** (260 nombres únicos), **45.872 subprogramas**, 0 fallos.
  - **100 % D3D11 (`DXBC`)** y **0 con fuente ShaderLab** (`m_Script` vacío, `m_ShaderIsBaked = True`).
  - 79 shaders están en `globalgamemanagers.assets` (siempre incluidos), entre ellos los `AggroCrab/*`.
  - Familias: AggroCrab 59 (16.345 variantes, 114,9 MB), otros/juego 80 (12.299), Standard/built-in 7,
    PostProcessing v2 24, Terrain 18, partículas/VFX 20, Amplify Impostors 6, AdvancedTerrainGrass 5,
    Custom 9, ASE 3, Legacy 6, ProBuilder 8, SC Post Effects 10, Tree Creator 4, SWS 1.
  - Ver D10: no se puede recompilar desde fuente; hará falta traducción DXBC→GLSL ES/SPIR-V o sustitución.
- **Texturas:** 2.892 `Texture2D` en `resources.assets` + `sharedassets*`; 2.752 con `m_StreamData`.
  Formatos: DXT1 1.763, DXT5 757, RGBA32 207, Alpha8 97, R8 63, RGB24 50, DXT5Crunched 29, BC7 25,
  DXT3 11 y R16 9. Tres mapas a **8192×8192** (`Map_Unfathom`, `Map_OpenOcean`, `Map_BleachedCity`),
  `Map_Flotsamvale` 6144², `Map_grove` 5168² y `Map_Pinbarge` 5080²; 16 texturas a 4096².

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
- **Verificado por análisis estático:**
  - `com.rlabrecque.steamworks.net.dll` y `com.playeveryware.eos.dll` son stubs; `SteamManager.get_Initialized`
    devuelve `false` constante y el juego no llama a Steamworks. `GameManager.InitSteamworks` no tiene
    llamadores y solo actuaría con `debugBuildSettings.steamworksActive`.
  - EOS: `Pretitle.Awake` (escena `level0`) crea en runtime un GameObject `"EOSManager"` con
    `EOSManager` (plugin) y `EOSProjectManager`; no hay componentes EOS en escenas. `EOSManager.Awake`
    inicializa EOS y enlaza con `EOSSDK-Win64-Shipping` (640 P/Invoke a esa DLL de Windows); en Android
    fallará la inicialización nativa. `EOSProjectManager.Login` sin `authPassword` del lanzador de Epic
    registra `"EOS: no exchange code, game was not launched from the Epic Games Launcher"` y no hace login;
    los logros quedan en no-op.
  - `EOSManager.Instance` (`EOSSingleton`) es un singleton C# perezoso y existe aunque falle el `Awake`.
  - Unity Services Analytics: 9 llamadas, todas desde `GameManager.InitAnalytics` (invocado en
    `<Start>d__88`); Purchasing no se usa.
  - `StreamingAssets/EOS/` tiene configuración por plataforma (incluida `eos_android_config.json`), pero
    los bindings gestionados solo apuntan a la DLL de Windows.
- **[verificar]** que la excepción de `EOSManager.Awake` en Android no aborte `Pretitle` (spike en
  dispositivo) y si `EOSBootstrapper.exe` hace alguna comprobación de propiedad.

## Otros datos

- El juego tiene actualizaciones post-lanzamiento ("Year of the Crab", opción de repetir jefes); el port debe
  tolerar distintas versiones o fijar una soportada. La build inspeccionada es `2.0.000.4.7`.
- El tamaño de instalación de PC (~7,9 GB) condiciona el espacio necesario en el móvil para la copia y la
  conversión.

## Fuentes

- Inspección local de la copia de Epic (`tools/inspect_game.py`; solo metadatos, sin contenido del juego).
- Análisis estático local con UnityPy/dnfile/dncil (fuera del repositorio); resultados en
  [`analisis-estatico.md`](analisis-estatico.md).
- Steam Web API: `https://store.steampowered.com/api/appdetails?appids=1887840`
- Catálogo público de Epic Games Store (GraphQL `searchStore`, términos "Another Crab")
- `https://github.com/insomniac-eeper/AnotherCrabsTreasure.GameLibs`
- `https://github.com/insomniac-eeper/AnotherCrabsTreasureTwitchIntegration`
- `https://github.com/YukkuriC/CrabTweaks`
- `https://github.com/Fcornaire/ACTBossesRespawner`
- `https://github.com/Deez-coder/ori-blind-forest-android-port` (referencia de arquitectura)
