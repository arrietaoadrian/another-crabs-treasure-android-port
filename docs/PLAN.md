# Plan por fases

Cada fase tiene un criterio de salida claro. El orden puede ajustarse según lo que revele la inspección.

## Fase 0 — Conocimiento del juego

- [x] Inspeccionar los NSP de Nintendo Switch disponibles (solo metadatos; ver `knowledge/switch-nsp.md`).
- [x] Conseguir una copia de **PC** válida: **Epic Games Store** (Windows, Mono), descargada en el móvil con Legendary (`guides/descargar-copia-pc.md`).
- [x] Ejecutar `tools/inspect_game.py` sobre la copia de Epic y documentar el informe.
- [x] Confirmar versión exacta de Unity (**2020.3.49f1**) y estructura de carpetas; API gráfica exacta pendiente de shaders.
- [x] Inventariar `Managed/` (166 DLLs), `StreamingAssets/` (2 bancos FMOD + 8 JSON), `Plugins/x86_64` (11 entradas) y archivos de assets (83 niveles, 83 sharedassets, 142 `.resS`, 0 bundles).
- [x] Documentar en `docs/knowledge/the-game.md` y revisar D3–D10.
- [x] Análisis estático en el móvil: inventario de shaders, audio FMOD, EOS/Steam/Analytics, Rewired,
      guardado/ajustes, componentes de escena y texturas (`docs/knowledge/analisis-estatico.md`).

**Salida:** ficha técnica completa (copia Epic `2.0.000.4.7`, 7,9 GB), inventario estático de riesgos y
decisiones D3–D10 revisadas con datos reales.

**Si solo hay copia de Switch:** pausar la hoja de ruta y decidir si se replantea como investigación
(extracción local de RomFS, versión de Unity, viabilidad de assets) antes de continuar.

## Fase 1 — Spikes de viabilidad

- [x] Toolchain Android arm64/IL2CPP de **Unity 2020.3.49f1** (Editor + Android Build Support + licencia
  Personal + HybridCLR v8.15.0), APK `host/Builds/ACTHostSpike.apk` compilado y **validado en SM-A366E
  (Android 17/API 37, Adreno 710, GLES3, Linear)**: hot update cargado con HybridCLR y ~120 fps. Queda probar
  páginas de 16 KB en otro dispositivo.
- [x] Carga básica de `Assembly-CSharp.dll` real con HybridCLR en Android: 58 DLLs de runtime cargadas y tipos
      `Pretitle`, `GameManager`, `EOSProjectManager` resueltos. Requirió preservar módulos/sistema en `link.xml`,
      metadatos AOT (incluido `netstandard`) y parchear `Rewired.Utils.ExternalTools` (interfaz `IExternalTools`)
      para evitar fallo de VTableSetUp de HybridCLR.
- [x] Instanciar `Pretitle` real en Android: `Awake`/`Start` ejecutados, EOS offline con parche `EOSManager`/`EOSSingleton`
      y `UserSettings` funcionando con `AudioManager.UpdateVolume` stub. **Pendiente:** escena `Pretitle`/`Title`
      convertida a AssetBundle, shim FMOD/Rewired y flujo completo hasta el menú.
- [x] Spike básico de shaders (D10): shader sustituto propio `AggroCrab/PropShaderSimple` sobre malla/textura del
  juego renderizado en el móvil. **Pendiente:** cobertura de familias/estrategia de sustitución o traducción masiva.
- [ ] Spike de Rewired (D6): `Platform_Fallback` en Android o shim de `ReInput`/`Player` + overlay táctil.
- [x] Spike de audio (D5): primer sample FSB5/Vorbis (`Lobster_Swing_1`) reconstruido a Ogg con header Vorbis y
  reproducido en Android con `AudioSource` (48 kHz, estéreo). **Pendiente:** decodificador/eventos masivos y FMOD shim.
- [x] Spike básico de assets: `Texture2D` (512×512 → ASTC_6x6) y `Mesh` (OBJ) extraídos del juego con UnityPy,
      empaquetados en AssetBundle Android y renderizados en dispositivo (`AssetBundle.LoadFromFile`).
      **Pendiente:** prefab/escena completa, lotes de recompresión y política para mapas 8192².
- [ ] Una escena del juego cargada y un shader del juego renderizando en el móvil.

**Salida:** informe con capturas y tiempos; arquitectura confirmada o corregida.

## Fase 2 — Convertidor en el dispositivo

- [ ] Binario .NET NativeAOT arm64 con el conversor.
- [ ] Empaquetado de assets a bundles de Unity 2020.3.49f1 (o carga directa si se mantiene la versión exacta).
- [ ] Conversión de texturas (ASTC/ETC2), mallas, shaders y referencias.
- [ ] Parches IL del juego (rutas, guardado, offline, hooks).
- [ ] Reanudable, con progreso y borrado opcional de originales.

**Salida:** conversión completa de la copia del juego en un móvil de pruebas.

## Fase 3 — Arranque del juego

- [ ] Bootstrap de escenas y carga de sistemas del juego.
- [ ] Neutralizar Steamworks / Epic Online Services / Unity Services / Purchasing (la build de Epic trae Steamworks y EOS a la vez).
- [ ] Resolver FMOD y Rewired (ver D5/D6).
- [ ] Llegar al menú principal sin errores críticos.

**Salida:** menú principal jugable en el móvil.

## Fase 4 — Jugabilidad y rendimiento

- [ ] Jugar una zona completa con entrada de mando.
- [ ] Objetivo de rendimiento (30/60 fps adaptativo, presets).
- [ ] Calentamiento de shaders y caché.
- [ ] Gestión de memoria y apertura perezosa de bundles.

**Salida:** primera zona completa jugable a fps aceptables.

## Fase 5 — App, lanzador y controles táctiles

- [ ] Lanzador con setup, Play, opciones gráficas, overlay y exportación de logs.
- [ ] Controles táctiles editables, iconos y vibración.
- [ ] Import/export de saves.

**Salida:** APK utilizable por terceros.

## Fase 6 — Pulido y releases

- [ ] Build reproducible.
- [ ] Pruebas en varios dispositivos.
- [ ] Documentación de usuario y releases numeradas.
