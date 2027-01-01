# Análisis estático de la copia PC (Epic Games Store)

**Fecha:** 2027-01-01
**Entrada:** copia PC Windows `2.0.000.4.7` instalada en el móvil (~7,9 GB), solo lectura.
**Herramientas:** UnityPy 1.26.3, dnfile 0.18.0 y dncil 1.0.2 en un venv temporal fuera del repositorio.
Los scripts y resultados intermedios no se publican; aquí solo se recogen los hechos verificados.

> Este documento complementa a [`the-game.md`](the-game.md). No contiene archivos, cadenas de configuración
> ni contenido del juego.

## 1. Build y PlayerSettings

- **Unity 2020.3.49f1**, scripting backend **Mono**, **Built-in Render Pipeline**.
- `BuildSettings.m_GraphicsAPIs = [2]` → **solo Direct3D11** en PC. `BuildSettings.m_Version = 2020.3.49f1`.
- `PlayerSettings.m_ActiveColorSpace = 1` → **Linear**.
- `PlayerSettings.activeInputHandler = 0` → **Input Manager clásico** (no Input System nuevo).
- Splash de Unity desactivado (`m_ShowUnitySplashScreen = False`, `m_ShowUnitySplashLogo = False`).
- Aspect ratios soportados: 4:3, 5:4, 16:10, 16:9 y otros.
- `boot.config`: `gfx-enable-gfx-jobs=1`, `gfx-enable-native-gfx-jobs=1`, `gc-max-time-slice=3`.
- `level0` es la escena de arranque (`Pretitle`); hay 83 niveles (`level0`–`level82`).
- `resources.resource` (341 MB) es un vídeo MP4 incrustado (H.264, 960×540, 30 fps), no un asset de Unity.
- `RuntimeInitializeOnLoads.json` y `ScriptingAssemblies.json` presentes.

## 2. Shaders (inventario completo)

Escaneados 85 archivos: `resources.assets`, `globalgamemanagers.assets` y los 83 `sharedassets*.assets`
(los niveles no contienen shaders).

- **261 objetos Shader**, **260 nombres únicos**, **45.872 subprogramas**, 0 fallos de lectura.
- Todos los objetos declaran plataforma `4` = **D3D11** y bytecode **`DXBC`**.
- **0 shaders con fuente ShaderLab**: `m_Script` vacío y `m_ShaderIsBaked = True`.
- Tipos de programa (`ptype`): 22.926 vertex SM4, 19.806 pixel SM4, 1.770 vertex SM5, 1.264 pixel SM5,
  53 hull SM5 y 53 domain SM5.
- 188 keywords únicas; más frecuentes: `DIRECTIONAL`, `FOG_EXP`, `FOG_EXP2`, `SHADOWS_SCREEN`,
  `LIGHTPROBE_SH`, `INSTANCING_ON`, `SHADOWS_CUBE`, `VERTEXLIGHT_ON`, `POINT`, `SPOT`, `SHADOWS_SOFT`.
- **79 shaders están en `globalgamemanagers.assets`** (incluidos siempre en el build), entre ellos los
  `AggroCrab/*` principales, `Standard`, `TextMeshPro/*`, `Hidden/PostProcessing/*`,
  `Hidden/SC Post Effects/*`, `Hidden/TerrainEngine/*`, `Skybox/6 Sided`, etc.

Distribución por familia:

| Familia | Shaders | Subprogramas | Bytecode |
| --- | ---: | ---: | ---: |
| AggroCrab (propios) | 59 | 16.345 | 114,9 MB |
| Otros/juego | 80 | 12.299 | 76,7 MB |
| Standard / built-in varios | 7 | 4.608 | 15,4 MB |
| PostProcessing v2 | 24 | 3.715 | 10,9 MB |
| Terrain built-in | 18 | 2.532 | 8,1 MB |
| Partículas / VFX | 20 | 2.076 | 9,2 MB |
| Amplify Impostors | 6 | 1.534 | 8,8 MB |
| AdvancedTerrainGrass | 5 | 924 | 3,6 MB |
| Custom / editor | 9 | 845 | 3,1 MB |
| ASE samples | 3 | 470 | 1,4 MB |
| Legacy built-in | 6 | 328 | 0,6 MB |
| ProBuilder | 8 | 138 | 0,4 MB |
| SC Post Effects | 10 | 48 | ~0 |
| Tree Creator | 4 | 8 | ~0 |
| SWS | 1 | 2 | ~0 |

Conclusión: no hay ShaderLab que recompilar. La estrategia de shaders del port debe ser traducción
DXBC→GLSL ES/SPIR-V o sustitución por shaders propios equivalentes (ver D10).

## 3. Audio (FMOD Studio)

- `StreamingAssets/Master Bank.bank` (343.381.952 B): RIFF con `FEV FMT` versión **141**; chunks
  `FMT ` (8 B), `LIST PROJ` (11.111.516 B) y `SND ` (332.270.392 B).
- El chunk `SND ` contiene **un único FSB5** en el offset 11.111.584: versión 1, **2.920 muestras**,
  cabeceras 310.276 B, tabla de nombres 67.616 B, datos 331.892.416 B, modo `0xF` = **Vorbis**.
- `Master Bank.strings.bank` (105.222 B): mismos encabezados FEV; tabla de nombres de eventos/parámetros.
- `fmodstudio.dll` es **FMOD Studio Runtime 2.2.26 (build 148250)** según su información de versión;
  exporta 1490 símbolos e importa solo `WS2_32`, `WINMM`, `KERNEL32`, `ADVAPI32` y `ole32`.
- `FMODUnity.dll` (218 KB, 333 tipos) declara **583 P/Invoke, todos con módulo `fmodstudio`**; incluye
  `FMODUnity.PlatformAndroid` (`GetPluginPath`, `GetBankFolder`, etc.).
- En escenas y assets: **451 `StudioEventEmitter`** en 55 archivos y **36 `StudioListener`** en 17 archivos.
- No hay `fmod.dll` separado en la copia PC.

## 4. Ensamblados y servicios

### Conteos

| Ensamblado | Tipos | Métodos / notas |
| --- | ---: | --- |
| `Assembly-CSharp.dll` | 2.169 | 15.477 métodos, 13.882 campos, 44 referencias |
| `Assembly-CSharp-firstpass.dll` | 1.128 | DOTween, DOTweenPro, TextMeshPro, FinalIK, Curvy; sin refs a servicios |
| `Rewired_Core.dll` | 1.293 | 1,9 MB; 13.388 métodos |
| `Rewired_Windows.dll` | 740 | 1,1 MB; ofuscado, solo Windows |
| `FMODUnity.dll` | 333 | 218 KB |
| `com.playeveryware.eos.core.dll` | 163 | 133 KB; `EOSManager` y `EOSSingleton` |
| `com.Epic.OnlineServices.dll` | 2.193 | 915 KB; 640 P/Invoke a `EOSSDK-Win64-Shipping` |

- `com.rlabrecque.steamworks.net.dll` es un stub (solo `<Module>`).
- `com.playeveryware.eos.dll` es un stub (`EOSDummyClass`).
- `com.playeveryware.eos-Editor.steam.utility.dll` es otro stub.
- Llamadas en `Assembly-CSharp.dll` (15.000 métodos analizados): Rewired 735 métodos distintos / 2.474
  llamadas; FMOD/FMODUnity 30 / 178; EOS/Epic 14 / 25; Unity.Services 6 / 9; Steamworks 0;
  Rewired_Windows 0; Purchasing 0.

### Flujo EOS y arranque

1. `Pretitle.Awake` (escena `level0`) llama a `InitEOSManager`: crea un GameObject `"EOSManager"`,
   `DontDestroyOnLoad`, y le añade `PlayEveryWare.EpicOnlineServices.EOSManager` y `EOSProjectManager`.
   No hay componentes EOS en ninguna escena ni asset.
2. `EOSManager.Awake` → `EOSSingleton.Init` → `ApplyCommandLineArguments`; si no hay plataforma,
   `InitializePlatformInterface` llama a `PlatformInterface.Initialize`, que enlaza con
   `EOSSDK-Win64-Shipping` (640 P/Invoke, todos a esa DLL de Windows). En Android esa librería no existe.
   `EOSSingleton.Tick` comprueba que la interfaz no sea null antes de usarla.
3. `EOSProjectManager.Start` → `Login`: lee `EOSManager.Instance.GetCommandLineArgsFromEpicLauncher().authPassword`;
   si está vacío registra `"EOS: no exchange code, game was not launched from the Epic Games Launcher"`
   y termina. Sin lanzador de Epic no hay login.
4. `UnlockAchievement` con `IsLoggedIn == false` devuelve `false` al callback sin llamar a EOS.
5. `EOSManager.get_Instance` es un singleton C# perezoso (`EOSSingleton`), así que `EOSManager.Instance`
   existe aunque falle la inicialización nativa.
6. `PlatformManager` lee la configuración de `StreamingAssets/EOS/` (existen `eos_android_config.json`,
   `eos_product_config.json`, etc.), pero los bindings gestionados solo apuntan a `EOSSDK-Win64-Shipping`.

### Servicios de Unity y Steam

- `SteamManager` de `Assembly-CSharp.dll` solo tiene `get_Initialized` (devuelve `false` constante).
- `GameManager.InitSteamworks` solo añade el componente si `debugBuildSettings.steamworksActive`; no se ha
  encontrado ningún llamador de `InitSteamworks` en el grafo de llamadas.
- `GameManager.InitAnalytics` se invoca desde `<Start>d__88`; llama a `UnityServices.InitializeAsync`,
  `AnalyticsService.StartDataCollection` y `CustomData` (9 llamadas en total).
- No hay llamadas a `UnityEngine.Purchasing`.

## 5. Guardado y ajustes

### Ruta de guardado

- `GameManager.get_persistentDataPath()` = `string.Format("{0}/{1}", Application.persistentDataPath, EOSManager.Instance.GetProductUserId())`.
- `EOSSingleton.GetProductUserId()` devuelve `s_localProductUserId`, que solo se asigna tras un login
  Connect correcto de EOS (`ClearConnectId` lo limpia).
- Sin login EOS, el valor es `null`: `string.Format` produce `{persistentDataPath}/`.
- `GetSavePath(slot)` concatena `persistentDataPath + savePaths[slot] + "SaveFile_" + slot + ".CRAB"`,
  con `savePaths = ["/Save1/", …, "/Save6/"]`. En offline la ruta queda con doble barra
  (`.../files//Save1/SaveFile_1.CRAB`), aceptable en Android/Linux pero conviene normalizarla.
- `InitSaveSlots` crea los directorios `persistentDataPath + savePaths[i]` si no existen.
- `ProductUserId.ToString()` es nativo (`EOS_ProductUserId_ToString`): si se asigna un `ProductUserId`
  no nulo en un shim, `string.Format` fallaría sin la librería nativa. El shim debe devolver un objeto
  con `ToString()` gestionado o parchear `persistentDataPath`.
- En PC, con login EOS, la ruta incluiría el ProductUserId como subcarpeta, de modo que el estado de
  login afecta a dónde se guarda.

### Formato y archivos

- `SaveData`: `Newtonsoft.Json.JsonConvert` + `UnityEngine.JsonUtility`; archivos `SaveFile_{slot}.CRAB`
  en `Save1`…`Save6` (6 ranuras), con copias `.bak` (`TOTALBACKUPSKEPT`) y control de versión.
- `SaveLoad.SaveGame` son dos sobrecargas vacías (`ret`); el guardado real pasa por `GameManager` y
  `SaveData.SaveActiveToFile` / `SaveScrobToFile`.
- `CrabFile` es un `ScriptableObject` con 55 métodos (tablas de valores, progreso, inventario, ajustes
  de asistencia…).
- `UserSettings`: `MAINPATH = persistentDataPath + "/UserSettings.userSettings"` y
  `REWIREDPATH = persistentDataPath + "/ControlMapping.userSettings"`, ambos JSON de `Newtonsoft`.
- Valores por defecto destacados: `framerateCap=60`, `maxFPS=0`, `vSync=0`, `resolution=0`,
  `displayMode=2`, `graphicsQuality=0`, `textureQuality=0`, `languageIndex=-1`, `textureQuality` y
  `graphicsQuality` en 0; post-procesado activo por defecto (motion blur, bloom, antialiasing, AO,
  sun shafts = 1); `screenshakeEnabled=1`; `inputPrompts=0`,
  `enableChapterSelect=0`.
- `validResolutionWidths/Heights` son arrays estáticos de 7 elementos; `InitResolutions` construye la
  lista a partir de `Display.main.systemWidth/systemHeight` y de esos arrays.
- `InitSettings` se llama desde `Pretitle.Start(true)` y desde `GameManager.AwakeInit(false)`.
- `UserDataStore_CrabFile` (85 métodos) serializa los mapeos de Rewired en `ControlMapping.userSettings`.

## 6. Input (Rewired)

- `Assembly-CSharp.dll` hace **2.474 llamadas a 735 métodos de Rewired**.
- Escenas: `Rewired.InputManager` en `level1`, `level2`, `level3` y **dos** en `level31`
  (GameObjects `Rewired Input Manager`); `RewiredEventSystem` y `RewiredStandaloneInputModule` en
  `level1`–`level3`.
- `Rewired_Core.dll`:
  - **55 funciones P/Invoke** con dos nombres de módulo: `SDL2` y `libSDL2-2.0.so.0` (110 `ImplMap`).
  - Clases de plataforma: `Platform_Fallback`, `Platform_InternalDriver`, `Platform_SDL2`,
    `Platform_WindowsUWP`, `Platform_Custom`; interfaces `IAndroidFallbackDS4Helper` e
    `IAndroidFallbackPlatformHelper`; cadenas `AndroidFallback`, `platformVars_android`,
    `GetAndroidAPILevel`, `Rewired_Android`, `android_supportUnknownGamepads`.
  - Referencias a `UnityEngine.Input` que incluyen táctil: `get_touchCount`, `get_touches`, `GetTouch`,
    `get_multiTouchEnabled`, `set_multiTouchEnabled`, `get_acceleration`, además de teclado, ratón y
    joystick.
  - **No hay librería nativa Android de Rewired en la copia PC** (solo plugins Windows).
- `Rewired_Windows.dll`: imports de `user32.dll`, `xinput*`, `Rewired_DirectInput`, `setupapi.dll`,
  `hid.dll`, `steam_api`, `steam_api64`, `Rewired_WindowsGamingInput`; solo Windows.

## 7. Escenas, componentes y texturas

- Escaneo de **342.855 `MonoBehaviour`** en 167 archivos (83 niveles + `resources.assets` + 83
  `sharedassets*`): 203 sin resolver (0,06 %).
- Componentes clave: `FMODUnity.StudioEventEmitter` 451 en 55 archivos; `StudioListener` 36 en 17;
  `Rewired.InputManager` 5; `GameManager` y `GameManagerLateUpdater` en `level1`–`level3`;
  `RewiredEventSystem`/`RewiredStandaloneInputModule` en `level1`–`level3`.
- `globalgamemanagers.assets`: 4.881 `MonoScript`, 79 `Shader`, 1 `ShaderVariantCollection`.
- **2.892 `Texture2D`** en `resources.assets` + `sharedassets*`: 2.752 con `m_StreamData` (datos en `.resS`).
  Formatos: DXT1 1.763, DXT5 757, RGBA32 207, R8 63, RGB24 50, DXT5Crunched 29, BC7 25, DXT3 11,
  R16 9, Alpha8 97.
- Tamaños máximos: tres mapas **8192×8192** (`Map_Unfathom`, `Map_OpenOcean`, `Map_BleachedCity`),
  `Map_Flotsamvale` 6144², `Map_grove` 5168², `Map_Pinbarge` 5080²; 16 texturas a 4096² (BC7/DXT5).

## 8. Incógnitas que quedan para Fase 1

- Confirmar en dispositivo que la excepción de `EOSManager.Awake` por ausencia de `EOSSDK-Win64-Shipping`
  no aborta `Pretitle.InitEOSManager` ni impide añadir `EOSProjectManager`.
- Confirmar si `Rewired_Core` puede inicializar en Android con `Platform_Fallback`/`UnityEngine.Input` o
  necesita la librería nativa Android de Rewired (no incluida) o un shim propio.
- Elegir estrategia de shaders (traducción DXBC→GLSL ES/SPIR-V o sustitución) y validar un shader
  `AggroCrab/*` en el móvil.
- Decidir audio: decodificador FSB5/Vorbis propio sobre Unity AudioSource, runtime FMOD 2.2.26 Android
  aportado por el jugador (licencia FMOD) o silencio inicial.
- Verificar si `EOSBootstrapper.exe` hace alguna comprobación de propiedad (no analizado en detalle; el
  port no lo usa).
