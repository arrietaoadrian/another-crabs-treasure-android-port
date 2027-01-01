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

## D3: Motor anfitrión Unity 2020.3.49f1 + arm64 + IL2CPP + HybridCLR (actualizada tras inspección, 2027-01-01)

* El juego usa **Unity 2020.3.49f1 LTS** (confirmado en la copia de Epic `2.0.000.4.7`) con backend **Mono**
  (`Assembly-CSharp.dll`), así que su código es C# gestionado normal y se puede parchear a nivel de IL.
* En Android, arm64 exige IL2CPP; las DLLs parcheadas del juego se cargarán con **HybridCLR** (intérprete IL
  sobre IL2CPP), igual que en Ori BF Port. HybridCLR declara soporte para la serie 2020.3.x.
* Decisión: usar **Unity 2020.3.49f1** como versión anfitriona para maximizar la compatibilidad de APIs y
  assets con el juego y evitar una migración completa de formato. Los parches serán sobre todo de integración
  (rutas, input, audio, servicios).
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
* **Pendiente:** formatos de textura originales, tamaños y si las texturas PC (BC/DXT) se pueden convertir sin
  pérdida apreciable; ver spike de Fase 1.

## D5: Audio FMOD: puente propio o decodificación, sin librerías propietarias (propuesta, 2027-01-01)

* `FMODUnity.dll` / `FMODUnityResonance.dll` llaman a `fmodstudio.dll` (Windows). No se pueden distribuir
  binarios de FMOD sin licencia y no existen para Android en la copia de PC.
* Confirmado: `StreamingAssets` solo contiene `Master Bank.bank` (327,5 MiB), `Master Bank.strings.bank`
  (102,8 KiB) y 8 JSON de EOS/Unity Services. No hay bancos por plataforma; hay un único banco de contenido.
  Nativos: `fmodstudio.dll`, `resonanceaudio.dll`, `xaudio2_9redist.dll`.
* Opciones a evaluar en este orden:
  1. Sustituir la capa `FMODUnity` por un shim propio que reproduzca los eventos usando audio de Unity
     (decodificando antes los bancos FSB5/Vorbis/FADPCM del jugador, si su formato lo permite).
  2. Usar el runtime FMOD para Android obtenido legalmente por el jugador (requiere licencia FMOD; no se
     incluye en el repo).
  3. Desactivar audio en una primera fase para avanzar en el resto del port.
* **Pendiente:** identificar el códec interno de los bancos y la complejidad de un reproductor/decodificador
  propio (spike de Fase 1).

## D6: Input: Rewired como punto de inyección (propuesta, 2027-01-01)

* Todo el input del juego pasa por `Rewired_Core.dll` (con backend nativo `Rewired_Windows.dll` en PC).
* Estrategia preferida: interceptar en `Rewired_Core` (o en la capa que use el juego) para alimentar un pad
  virtual desde los controles táctiles y desde mandos Android, como el `OriPortVirtualPad` de Ori BF Port.
* Alternativa: parchear los puntos de llamada del juego si Rewired resulta difícil de puentear.
* **Pendiente:** confirmar si Rewired incluye backend Android en la DLL o depende de plugins nativos.

## D7: Offline primero: servicios online neutralizados (propuesta, 2027-01-01)

* Sin login de Steam/Epic ni servicios online en una primera versión. La build de Epic contiene **a la vez**
  Steamworks (`com.rlabrecque.steamworks.net` + `steam_api64.dll`) y **EOS** (`com.playeveryware.eos*.dll`,
  `com.Epic.OnlineServices.dll`, `EOSSDK-Win64-Shipping.dll`), además de `Unity.Services.*` y
  `UnityEngine.Purchasing`; todos se sustituyen por stubs propios o se desactivan por parche.
* No se simula identidad de Steam/Epic ni propiedad del juego: solo se evita que el juego falle al no encontrarlos.
* `EOSBootstrapper.exe` es la entrada que declara Epic en el manifiesto y ejecuta `AnotherCrabsTreasure.exe`;
  no es DRM de terceros, pero **[verificar]** si hace alguna comprobación de propiedad. El port no lo usa.
* La copia de Epic Games Store (Windows) es una fuente válida igual que la de Steam (D2, D9).
* Logros/logros locales y guardado local pueden añadirse más adelante.

## D8: Guardado en `persistentDataPath` (propuesta, 2027-01-01)

* Los saves de PC están en `%USERPROFILE%\AppData\LocalLow\Aggro Crab\AnotherCrabsTreasure` (archivos `.crab`).
* El port redirigirá la carpeta de guardado a `Application.persistentDataPath` e incluirá importación/exportación
  de saves de PC en el lanzador, una vez se confirme compatibilidad de formato.

## D9: Entrega: conversión en el dispositivo como norte, pipeline PC para desarrollo (2027-01-01)

* Norte del proyecto: el jugador copia su carpeta del juego al móvil y la app lo convierte allí, sin PC.
* Durante el desarrollo se permite un pipeline en PC (Unity Editor + scripts) como oráculo y para iterar más
  rápido, igual que en Ori BF Port.

## D10: Shaders: inventariar antes de decidir (actualizada tras inspección, 2027-01-01)

* La copia de Epic no contiene DLLs de URP ni HDRP; todo apunta a **Built-in Render Pipeline** con
  PostProcessing v2, SC Post Effects y Amplify Impostors. **Pendiente** confirmar el pipeline y la API gráfica
  exacta de Windows (previsiblemente D3D11) e inventariar shaders y variantes.
* Opciones a evaluar tras el inventario:
  1. Recompilar desde ShaderLab si los assets conservan el código fuente (lo ideal).
  2. Traducir bytecode DXBC a GLSL ES/SPIR-V (reutilizando el enfoque del lifter de Ori BF Port, GPL).
  3. Sustituir shaders problemáticos por equivalentes propios.
* Los shaders de post-procesado (PostProcessing v2, SC Post Effects) y Amplify Impostors se tratarán como parte
  del inventario; los assets están en archivos serializados clásicos (`levelN`, `sharedassets*.assets`,
  `resources.assets`), sin bundles.
