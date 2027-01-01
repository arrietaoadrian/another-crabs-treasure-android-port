# El juego: hechos verificados y por verificar

A fecha 2027-01-01. Todo lo marcado como **[verificar]** requiere el informe de `tools/inspect_game.py` o una
copia del juego.

> **Copia disponible:** de momento solo se ha inspeccionado la versión de **Nintendo Switch** (dos NSP:
> base y actualización). Ver [`switch-nsp.md`](switch-nsp.md). Los datos de abajo (Mono, FMOD, Rewired...)
> corresponden a la versión de **PC**, que es la necesaria para la ruta de port planificada (sirve tanto la de **Steam** como la de **Epic Games Store**, ambas Windows + Unity Mono).

## Ficha

- **Nombre:** Another Crab's Treasure
- **Steam AppID:** 1887840
- **Epic Games Store:** disponible (App ID `0b2f91f828b54f7baaabc88e7b288849`, namespace `5cc2b4fdaa2d4c5eaf54f5350083007c`, según el catálogo público de Epic)
- **Desarrolladora / editora:** Aggro Crab
- **Lanzamiento:** 25 de abril de 2024
- **Plataformas:** Windows (Steam y Epic Games Store), consolas; **no** tiene versión Linux/macOS en Steam.
- **Precio:** de pago.
- **Requisitos mínimos (Steam):** Windows 10+, CPU 2.5 GHz, 4 GB RAM, GPU GTX 970 o equivalente, DirectX 10,
  6 GB de disco.
- **Reviews en Steam:** ~17.300 (a la fecha de consulta).
- **Ejecutable:** `AnotherCrabsTreasure.exe`
- **Carpeta de datos:** `AnotherCrabsTreasure_Data`

Fuente: Steam Web API `appdetails` (AppID 1887840) y repositorios de mods citados abajo.

## Motor y scripting

- **Unity moderno** con ensamblados divididos en módulos (`UnityEngine.CoreModule.dll`, etc.).
  **[verificar]** versión exacta; probablemente 2021.3 o 2022.3 LTS.
- **Backend Mono**, no IL2CPP: existen `AnotherCrabsTreasure_Data/Managed/Assembly-CSharp.dll` y
  `Assembly-CSharp-firstpass.dll`; los mods usan **BepInEx 5 (rama Unity Mono)**.
- Modding confirmado por la comunidad:
  - `insomniac-eeper/AnotherCrabsTreasure.GameLibs`: DLLs "stripped and publicized" de la versión
    `1.0.103.3-minimal` (Unity Game Libs NuGet). Lista completa de ensamblados.
  - `insomniac-eeper/AnotherCrabsTreasureTwitchIntegration` (BepInEx 5, Harmony).
  - `YukkuriC/CrabTweaks` (BepInEx 5, Harmony).
  - `Fcornaire/ACTBossesRespawner` (BepInEx 5, probado en 1.0.102.5).
  - `Jarlyk/ACT.AutoSplitter`, `thmrow/CrabSaveManager`, `growaleaf/another-crabs-treasure-stat-planner`.

## Ensamblados gestionados destacados (`Managed/`)

Extraídos de la lista pública de `AnotherCrabsTreasure.GameLibs`:

| Área | Ensamblados |
| --- | --- |
| Juego | `Assembly-CSharp.dll`, `Assembly-CSharp-firstpass.dll` |
| Audio | `FMODUnity.dll`, `FMODUnityResonance.dll` |
| Input | `Rewired_Core.dll`, `Rewired_Windows.dll` |
| Narrativa | `Ink-Libraries.dll` (Ink de inkle) |
| Animación / escena | `DOTween.dll`, `DOTweenPro.dll`, `DemiLib.dll`, `Dreamteck.Splines.dll`, `Dreamteck.Utilities.dll`, `Cinemachine.dll`, `Unity.Timeline.dll`, `Unity.Animation.Rigging.dll` |
| Render / shaders | `Unity.Postprocessing.Runtime.dll`, `sc.posteffects.runtime.dll` (SC Post Effects), `AmplifyImpostors.dll`, `Unity.Polybrush.dll`, `Unity.ProBuilder*.dll` |
| UI / texto | `UnityEngine.UI.dll`, `Unity.TextMeshPro.dll` |
| Red / servicios | `com.rlabrecque.steamworks.net.dll`, `Unity.Services.Analytics.dll`, `Unity.Services.Core*.dll`, `UnityEngine.Purchasing*.dll`, `Purchasing.Common.dll` |
| Utilidades | `Newtonsoft.Json.dll`, `Unity.Mathematics.dll`, `Unity.Burst.dll`, `NaughtyAttributes.Core.dll`, `AIToASE.dll` (animación de texto), `Unity.MemoryProfiler.dll` |

Implicaciones:
- **FMOD** es el sistema de audio (no AudioClips de Unity). Ver D5.
- **Rewired** es el sistema de input. No usa el Input System nuevo ni el legacy directamente.
- **Ink** es C# puro; sin problema previsible.
- **Steamworks** (`com.rlabrecque.steamworks.net`) y **Unity Services** están presentes; habrá que neutralizarlos
  offline (D7). En la build de **Epic** puede haber además **Epic Online Services (EOS)** (DLLs
  `Epic.OnlineServices.dll` / `EOSSDK-Win64-Shipping.dll`) **[verificar]**. La build de Epic es de Windows y no
  debería cambiar el backend Mono ni los assets; solo la capa de servicios/online **[verificar con el informe]**.
- Los shaders de post-procesado y los impostores son candidatos a problemas de traducción/rendimiento.

## Audio (FMOD)

- `FMODUnity.dll` + `FMODUnityResonance.dll`; en Windows usa `fmod.dll` / `fmodstudio.dll`
  **[verificar]** nombres y presencia en `Plugins/x86_64`.
- **[verificar]** bancos en `StreamingAssets` (p. ej. `Master.bank`, `Master.strings.bank`, `*.bank`), tamaño
  total y formatos internos (FSB5, Vorbis, ADPCM...).
- **[verificar]** si `StreamingAssets` incluye bancos de otras plataformas (Android) o solo Windows.

## Input (Rewired)

- `Rewired_Core.dll` + `Rewired_Windows.dll`.
- Steam indica "Full controller support", "Gamepad Recommended", soporte DualShock/DualSense.
- **[verificar]** si `Rewired_Core` trae backend Android o si depende de `Rewired_Windows`/plugins nativos.

## Guardado

- Ruta en PC (según README de ACTBossesRespawner):
  `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure`
- Archivos de guardado con extensión `.crab`; parece haber 3 carpetas/ranuras.
- **[verificar]** estructura exacta y compatibilidad con el port.

## Assets, shaders y render

- Juego 3D en tercera persona (soulslike), mundo submarino.
- **[verificar]** pipeline de render: Built-in RP, URP o HDRP; APIs gráficas configuradas en Windows.
- **[verificar]** si los shaders están en `sharedassets*` / `resources.assets` / bundles y si conservan
  ShaderLab y bytecode D3D11.
- **[verificar]** estructura de datos: `levelN`, `sharedassetsN.assets`, `resources.assets`, `.resS`,
  `StreamingAssets` (vídeos, FMOD, datos de Ink, Addressables?).
- **[verificar]** plugins nativos en `Plugins/x86_64` (FMOD, Rewired, posiblemente otros).

## Otros datos

- Precio y disponibilidad no afectan al port.
- No se conoce antitamper/DRM más allá de Steamworks/EOS **[verificar]**.
- La build de Epic Games Store es de Windows; no se espera que cambie el backend Mono ni los assets, solo la capa de
  servicios/online **[verificar con el informe]**.
- El juego tiene actualizaciones post-lanzamiento ("Year of the Crab", opción de repetir jefes en 1.0.103+);
  el port debe tolerar distintas versiones o fijar una soportada.

## Fuentes

- Steam Web API: `https://store.steampowered.com/api/appdetails?appids=1887840`
- Catálogo público de Epic Games Store (GraphQL `searchStore`, términos "Another Crab")
- `https://github.com/insomniac-eeper/AnotherCrabsTreasure.GameLibs`
- `https://github.com/insomniac-eeper/AnotherCrabsTreasureTwitchIntegration`
- `https://github.com/YukkuriC/CrabTweaks`
- `https://github.com/Fcornaire/ACTBossesRespawner`
- `https://github.com/Deez-coder/ori-blind-forest-android-port` (referencia de arquitectura)
