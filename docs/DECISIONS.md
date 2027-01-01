# Decisiones

Formato: cada decisión tiene fecha, contexto, decisión y alternativas. Se pueden revisar cuando haya datos nuevos.

## D1: Proyecto comunitario, solo código propio, GPL-3.0-or-later (2027-01-01)

* El repositorio publica solo código, herramientas y documentación propios. **Nunca** se suben DLLs, assets,
  shaders, bancos de audio, vídeos, textos ni ningún otro contenido del juego.
* La app final no incluirá contenido del juego: cada jugador parte de su copia de PC (Steam o Epic Games Store).
* Licencia GPL-3.0-or-later, compatible con Ori BF Port y con los kits de UI de los que bebe ese proyecto.
* No se implementa ningún bypass de DRM ni de Steam/Epic; el juego dispone de caminos offline que se usarán.

## D2: Aprender de Ori BF Port, no copiarlo a ciegas (2027-01-01)

Ori BF Port resolvió un problema distinto (Unity 5.3, 2015) y sus piezas específicas (lifter DXBC, shims de
partículas legacy, reescritura de assets 5.3) no aplican directamente. Sí se reutilizan sus ideas:

* Conversión en el dispositivo mediante un binario nativo (.NET NativeAOT) lanzado por la app.
* APK propio con lanzador + runtime Unity + convertidor; datos convertidos en almacenamiento externo.
* Hooks en las DLLs del juego con Mono.Cecil (parches como reglas, sin publicar código parcheado).
* Carga de las DLLs del juego con HybridCLR si el backend final es IL2CPP.
* Controles táctiles por capas nativas Java sobre la vista de Unity.

Si se reutiliza código GPL de Ori BF Port, se hará con atribución y manteniendo GPL-3.0-or-later.

**Revisión del repo de Ori (Fase 1, 2027-01-01):** piezas reutilizables/adaptables:
- `converter/HybridClrSpike` (`OriPortStart.cs`, `HclrBuild.cs`, `GameDllTest.cs`): patrón de carga HybridCLR con
  metadatos AOT suplementarios (`RuntimeApi.LoadMetadataForAOTAssembly`), DLLs del juego como hot-update y
  `externalHotUpdateAssembliyDirs`; `PlayerSettings.stripEngineCode=false`, `Minimal` (en 2020.3: `Low`).
- `unity/Assets/OriPort/Platform` (boot, rutas, escenas desde `AssetBundle`, overlay/rendimiento, warmup de
  shaders) y `ui-kits/launcher` + `ui-kits/touch-controls`: lanzador/táctil Java reutilizables.
- `converter/Spike` + `converter/Phone`: estructura del convertidor (DXBC/GLSL/ETC2/audio/parches IL) como base a
  adaptar; `docs/knowledge` (shaders, converter, rendering, input, audio) como guía.
- No aplica tal cual: lifter DXBC/GLSL y shims de partículas de Unity 5.3 (ACT es Unity 2020.3, 3D, Built-in RP,
  FMOD 2.2.26, Rewired). Estrategia de shaders de Ori: escribir un shader móvil propio con keywords y mapear
  materiales en vez de traducir cada variante.
- **Hallazgos Fase 1 en ACT:** Unity 2020.3 necesita `link.xml` preservando todos los módulos `UnityEngine.*`,
  `mscorlib`, `System`, `System.Core`, `System.Xml`; sin ello IL2CPP recorta tipos que el código del juego usa
  (`DepthTextureMode`, `LODGroup`, `Cloth`, `Action\`4`, `XmlWriter`, `HostTopology`...). **No** hay que cargar
  `netstandard.dll` como ensamblado (duplica `System.String`/tipos y produce `ArrayTypeMismatch`); HybridCLR mapea
  `netstandard` internamente a mscorlib/System/System.Core (`Image::FindNetStandardExportedType`). 
  `Rewired.Utils.ExternalTools` (en `Assembly-CSharp`) provoca `VTableSetUp fail` al implementar `IExternalTools`;
  un parche de spike quitando esa interfaz permite cargar el assembly y resolver tipos. `Pretitle.InitEOSManager`
  instancia `EOSManager`; `EOSManager.OnEnable/Awake` llaman a `Application.add_quitting` y al SDK nativo
  `EOSSDK-Win64-Shipping`, así que el spike parchea `com.playeveryware.eos.core.dll` (`EOSManager.Awake/Update/
  OnEnable/OnDisable/OnApplicationFocus/OnApplicationPause/OnApplicationQuitting` y `EOSSingleton.Init/
  InitializePlatformInterface/Tick` a `ret`). El convertidor final debe aplicar parches equivalentes.

## D3: Motor anfitrión Unity 2020.3.49f1 + arm64 + IL2CPP + HybridCLR (actualizada tras inspección, 2027-01-01)

* El juego usa **Unity 2020.3.49f1 LTS** (confirmado en la copia de Epic `2.0.000.4.7`) con backend **Mono**
  (`Assembly-CSharp.dll`), así que su código es C# gestionado normal y se puede parchear a nivel de IL.
* En Android, arm64 exige IL2CPP; las DLLs parcheadas del juego se cargarán con **HybridCLR** (intérprete IL
  sobre IL2CPP), igual que en Ori BF Port. **Verificado en Fase 1:** HybridCLR **v8.15.0** es la última rama
  que soporta Unity 2020.3.x; a partir de v9.0.0 se eliminó el soporte de 2019.4/2020.3/2021.3, así que el
  host fija `com.code-philosophy.hybridclr` en `v8.15.0` (paquete MIT incrustado en `host/Packages`, no se
  versiona en el repo; `tools/setup_host.ps1` lo descarga). Se instaló y generó correctamente en Unity
  2020.3.49f1.
* Decisión: usar **Unity 2020.3.49f1** como versión anfitriona para maximizar la compatibilidad de APIs y
  assets con el juego y evitar una migración completa de formato. Los parches serán sobre todo de integración
  (rutas, input, audio, servicios).
* **Verificado en Fase 1 (dispositivo):** toolchain Android arm64/IL2CPP funcional con Unity 2020.3.49f1 +
  Android Build Support (OpenJDK 8, NDK r19, SDK build-tools 30.0.2, plataformas 29/30), licencia Unity
  Personal y HybridCLR 8.15.0; APK de spike (Linear, GLES3/Vulkan, minSdk 26, targetSdk 30) instalado en
  Samsung SM-A366E (Android 17/API 37, Adreno 710, GLES3, página 4096 B): carga `HotUpdate.dll.bytes` con
  HybridCLR y ~120 fps en escena trivial. En APK, `StreamingAssets` se lee con `UnityWebRequest` (no `File`).
* **A validar en Fase 1:** toolchain Android de 2020.3.49f1 (módulo Android/IL2CPP, Gradle/NDK, targetSdk y
  páginas de 16 KB). Si bloquea en Android actual, plan B: host Unity 2022.3 LTS con conversión de assets.
* Alternativa descartada de momento: Mono en Android (solo ARMv7 en versiones soportadas; los móviles modernos
  son arm64).

## D4: Assets: conversión ligera, no migración de formato (actualizada tras inspección, 2027-01-01)

* Confirmado: los assets son archivos serializados clásicos de Unity 2020.3.49f1 — **83 niveles** (`level0`…),
  **83 `sharedassets*.assets`**, **142 `.resS`**, `resources.assets` (+ `.resS`), `resources.resource` y
  `resources/unity_builtin_extra`; **0 AssetBundles/Addressables**.
* Al usar la misma versión exacta (2020.3.49f1) el convertidor no necesita reescribir layouts ni migrar el
  formato: puede leer los archivos del juego y empaquetar bundles de 2020.3.49f1 con las mismas clases, o
  mantener los datos serializados si conviene.
* Tareas previsibles: recompresión de texturas para GPU móvil (ASTC/ETC2 según soporte), mallas si procede,
  shaders (D10), remapeo de referencias, listas de precarga y apertura perezosa.
* Verificado en el análisis estático: 2.892 `Texture2D` (2.752 con `m_StreamData` en `.resS`), formatos
  DXT1 1.763, DXT5 757, RGBA32 207, Alpha8 97, R8 63, RGB24 50, DXT5Crunched 29, BC7 25, DXT3 11 y R16 9;
  tres mapas a 8192×8192 (`Map_Unfathom`, `Map_OpenOcean`, `Map_BleachedCity`), uno a 6144², dos ~5K y
  16 a 4096². Las texturas PC son DXT/BC y los mapas enormes son un riesgo de VRAM: el convertidor deberá
  recompresión a ASTC/ETC2 y/o reducir resolución con mip streaming.
* **Spike Fase 1 validado en dispositivo:** textura extraída del juego (512×512 DXT5 → PNG → **ASTC_6x6**) y malla
  `PlasticSword_LOD0` exportada a OBJ; AssetBundle Android cargado con `AssetBundle.LoadFromFile` y renderizado en
  SM-A366E (Adreno 710, GLES3, Linear) con shader Standard. UnityPy decodifica las texturas; falta el flujo masivo.
* **Pendiente:** validar calidad/tiempos de recompresión masiva y decidir resolución máxima de mapa.

## D5: Audio FMOD: puente propio o decodificación, sin librerías propietarias (actualizada tras análisis estático, 2027-01-01)

* `FMODUnity.dll` llama solo a `fmodstudio.dll` (583 P/Invoke, módulo `fmodstudio`; FMOD Studio Runtime
  **2.2.26 build 148250** en PC). No se pueden distribuir binarios de FMOD sin licencia y no existen para
  Android en la copia de PC.
* Confirmado: `StreamingAssets` solo contiene `Master Bank.bank` (327,5 MiB), `Master Bank.strings.bank`
  (102,8 KiB) y 8 JSON de EOS/Unity Services. No hay bancos por plataforma.
* **Verificado:** `Master Bank.bank` es RIFF `FEV FMT` versión 141; el chunk `SND ` contiene **un único FSB5**
  (versión 1, 2.920 muestras, modo `0xF` = **Vorbis**, 331.892.416 B de datos). `Master Bank.strings.bank`
  contiene las tablas de nombres de eventos/parámetros.
* Hay 451 `StudioEventEmitter` (55 archivos) y 36 `StudioListener` (17 archivos) en escenas y assets.
* Opciones a evaluar en este orden:
  1. Sustituir la capa `FMODUnity` por un shim propio que reproduzca los eventos con audio de Unity
     (decodificando el banco FSB5/Vorbis del jugador con libvorbis/stb_vorbis o decodificador propio; los
     eventos y parámetros se reconstruyen desde el banco/strings).
  2. Usar el runtime FMOD Studio Android 2.2.26 obtenido legalmente por el jugador (licencia FMOD; no se
     incluye en el repo).
  3. Desactivar audio en una primera fase para avanzar en el resto del port.
* **Spike Fase 1 validado:** el banco se decodifica sin FMOD leyendo el FSB5 (2.920 samples reconstruibles a Ogg con
  `fsb5`+libvorbis; p. ej. `Lobster_Swing_1` 48 kHz estéreo 1,01 s) y suena en Android con `AudioSource` (asset
  bundle). **Pendiente:** automatizar la reconstrucción Ogg en el convertidor (o decodificador nativo), mapear los
  2.920 samples a eventos/parámetros del `Master Bank.strings.bank` y el shim de `FMODUnity`/emitters.

## D6: Input: Rewired como punto de inyección (actualizada tras análisis estático, 2027-01-01)

* Todo el input del juego pasa por `Rewired_Core.dll` (con backend nativo `Rewired_Windows.dll` en PC):
  2.474 llamadas a 735 métodos de Rewired; `UserDataStore_CrabFile` guarda los mapeos.
* Componentes en escenas: `Rewired.InputManager` en `level1`, `level2`, `level3` y dos en `level31`;
  `RewiredEventSystem` y `RewiredStandaloneInputModule` en `level1`–`level3`.
* Verificado: `Rewired_Core.dll` solo tiene 55 P/Invoke con módulo `SDL2`/`libSDL2-2.0.so.0`, incluye
  `Platform_Fallback`/`Platform_SDL2`, interfaces `IAndroidFallback*` y cadenas `Rewired_Android`, pero la
  copia PC **no trae librería nativa Android de Rewired**. `PlayerSettings.activeInputHandler = 0`
  (Input Manager clásico) y `Rewired_Core` referencia `UnityEngine.Input` táctil (`touches`, `GetTouch`,
  `multiTouchEnabled`, `acceleration`).
* Estrategia preferida: interceptar en `Rewired_Core` (o en la capa que use el juego) para alimentar un pad
  virtual desde los controles táctiles y desde mandos Android, como el `OriPortVirtualPad` de Ori BF Port.
  Alternativas: probar `Platform_Fallback` con `UnityEngine.Input` en Android, aportar la librería Android
  de Rewired, o parchear los puntos de llamada del juego.
* **Spike Fase 1 (dispositivo):** `Rewired.InputManager` real (Rewired 1.1.49.2.U2020) se instancia en Android
  sin fallo de `libSDL2`; avisa `DataFiles is missing or corrupt` porque el componente creado dinámicamente no
  tiene la referencia serializada `DataFiles` de la escena/prefab. Hay que cargar el `InputManager` con sus
  datos (escena/prefab convertido o asignación desde el `RewiredData` del juego) y verificar el backend Android
  elegido; si no basta, shim de `ReInput`/`Player` y overlay táctil.

## D7: Offline primero: servicios online neutralizados (actualizada tras análisis estático, 2027-01-01)

* Sin login de Steam/Epic ni servicios online en una primera versión. La build de Epic contiene **a la vez**
  Steamworks (`com.rlabrecque.steamworks.net` + `steam_api64.dll`) y **EOS** (`com.playeveryware.eos*.dll`,
  `com.Epic.OnlineServices.dll`, `EOSSDK-Win64-Shipping.dll`), además de `Unity.Services.*` y
  `UnityEngine.Purchasing`; todos se sustituyen por stubs propios o se desactivan por parche.
* No se simula identidad de Steam/Epic ni propiedad del juego: solo se evita que el juego falle al no encontrarlos.
* **Verificado:**
  - Steamworks es un stub (solo `<Module>` en `com.rlabrecque.steamworks.net.dll`), `SteamManager.get_Initialized`
    devuelve `false` constante, el juego no llama a Steamworks y `GameManager.InitSteamworks` no tiene llamadores.
  - EOS: no hay componentes EOS en escenas. `Pretitle.Awake` (escena `level0`) crea en runtime el GameObject
    `"EOSManager"` y le añade `EOSManager` (plugin) + `EOSProjectManager`. `EOSManager.Awake` → `EOSSingleton.Init`
    enlaza con `EOSSDK-Win64-Shipping` (640 P/Invoke a esa DLL de Windows): en Android fallará la init nativa;
    `Tick` comprueba null. `EOSProjectManager.Login` sin `authPassword` del lanzador de Epic registra
    `"EOS: no exchange code, game was not launched from the Epic Games Launcher"` y no hace login; los logros
    quedan en no-op. `EOSManager.Instance` (`EOSSingleton`) es un singleton C# perezoso y sigue existiendo.
  - **Riesgo de guardado:** `GameManager.get_persistentDataPath()` incluye `EOSManager.Instance.GetProductUserId()`;
    sin login es `null` (ruta `{persistentDataPath}/`), pero `ProductUserId.ToString()` es nativo. El shim de EOS
    debe evitar la inicialización nativa, no romper `Pretitle` y devolver un ID estable con `ToString()` gestionado
    (o parchear `persistentDataPath`).
  - Unity Analytics: 9 llamadas, todas desde `GameManager.InitAnalytics` (`<Start>d__88`), neutralizables;
    Purchasing no se usa.
* Plan: shim propio/gestionado de `EOSManager`/`EOSSingleton` y `EOSProjectManager`, desactivar `InitAnalytics`,
  y no incluir `EOSSDK` ni `steam_api` en el APK.
* La copia de Epic Games Store (Windows) es una fuente válida igual que la de Steam (D2, D9).
* `EOSBootstrapper.exe` es la entrada que declara Epic en el manifiesto y ejecuta `AnotherCrabsTreasure.exe`;
  no es DRM de terceros, pero **[verificar]** si hace alguna comprobación de propiedad. El port no lo usa.
* Logros locales y guardado local pueden añadirse más adelante.

## D8: Guardado en `persistentDataPath` (actualizada tras análisis estático, 2027-01-01)

* Los saves de PC están en `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure` (archivos `.crab`).
* **Verificado:** 6 ranuras `Save1`…`Save6/SaveFile_{slot}.CRAB` (JSON con `Newtonsoft.Json`/`JsonUtility`,
  backups `.bak`, control de versión); ajustes en `UserSettings.userSettings` y mapeos en
  `ControlMapping.userSettings`; `SaveData` hace el guardado real (`SaveLoad.SaveGame` son no-ops vacíos).
* La ruta real es `Application.persistentDataPath + "/" + GetProductUserId()`; sin login EOS queda
  `{persistentDataPath}/` y los archivos en `.../files//SaveN/...` (doble barra). El port normalizará la
  ruta o fijará un ProductUserId gestionado estable mediante el shim de EOS, y mantendrá las 6 ranuras y
  los `.bak`.
* El port redirigirá la carpeta de guardado a `Application.persistentDataPath` e incluirá importación/exportación
  de saves de PC en el lanzador, una vez se confirme compatibilidad real de los `.crab` de PC con el port.

## D9: Entrega: conversión en el dispositivo como norte, pipeline PC para desarrollo (2027-01-01)

* Norte del proyecto: el jugador copia su carpeta del juego al móvil y la app lo convierte allí, sin PC.
* Durante el desarrollo se permite un pipeline en PC (Unity Editor + scripts) como oráculo y para iterar más
  rápido, igual que en Ori BF Port.

## D10: Shaders: traducir DXBC o sustituir; no hay ShaderLab (actualizada tras análisis estático, 2027-01-01)

* **Verificado:** Built-in Render Pipeline (sin DLLs de URP/HDRP), API de PC **solo D3D11** (`m_GraphicsAPIs = [2]`).
* Inventario completo (85 archivos, incluido `globalgamemanagers.assets`): **261 objetos Shader** (260 nombres
  únicos), **45.872 subprogramas**, todos plataforma `4` (D3D11) y bytecode **`DXBC`**; **0 con fuente
  ShaderLab** (`m_Script` vacío, `m_ShaderIsBaked = True`); 0 fallos.
* 79 shaders están en `globalgamemanagers.assets` (siempre incluidos), entre ellos los `AggroCrab/*`.
  Familias: AggroCrab 59 (16.345 variantes, 114,9 MB), otros/juego 80 (12.299), Standard/built-in 7 (4.608),
  PostProcessing v2 24 (3.715), Terrain 18, partículas/VFX 20, Amplify Impostors 6, AdvancedTerrainGrass 5,
  Custom 9, ASE 3, Legacy 6, ProBuilder 8, SC Post Effects 10, Tree Creator 4, SWS 1.
* Opciones (la 1 queda descartada al no haber fuente):
  1. ~~Recompilar desde ShaderLab~~.
  2. Traducir bytecode DXBC a GLSL ES/SPIR-V (reutilizando el enfoque del lifter de Ori BF Port, GPL) o
     traducir en tiempo de conversión.
  3. Sustituir shaders por equivalentes propios: primero los built-in/Standard/PostProcessing/Terrain/partículas
     (familias conocidas), después los 59 `AggroCrab/*` propios que concentran el 36 % de las variantes.
* Los shaders de post-procesado (PostProcessing v2, SC Post Effects) y Amplify Impostors se tratarán como parte
  del inventario; los assets están en archivos serializados clásicos, sin bundles.
* **Pendiente (Fase 1):** spike de traducción/sustitución con un shader `AggroCrab/*` y uno `Standard`
  renderizando en el móvil.
