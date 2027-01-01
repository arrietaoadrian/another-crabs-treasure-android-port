# Plan por fases

Cada fase tiene un criterio de salida claro. El orden puede ajustarse según lo que revele la inspección.

## Fase 0 — Conocimiento del juego

- [x] Inspeccionar los NSP de Nintendo Switch disponibles (solo metadatos; ver `knowledge/switch-nsp.md`).
- [x] Conseguir una copia de **PC** válida: el usuario tiene la de **Epic Games Store** (Windows, Mono), válida para la ruta.
- [ ] Copiar la copia de Epic al teléfono (o ejecutar el inspector en el PC) y publicar el informe de `tools/inspect_game.py`.
- [ ] Confirmar versión exacta de Unity, API gráfica y estructura de carpetas.
- [ ] Inventariar `Managed/`, `StreamingAssets/`, `Plugins/`, bancos FMOD y archivos de assets.
- [ ] Documentar en `docs/knowledge/the-game.md`.

**Salida:** ficha técnica completa y decisiones D3–D10 revisadas con datos reales.

**Si solo hay copia de Switch:** pausar la hoja de ruta y decidir si se replantea como investigación
(extracción local de RomFS, versión de Unity, viabilidad de assets) antes de continuar.

## Fase 1 — Spikes de viabilidad

- [ ] Texture2D + Mesh + prefab de ACT cargados en Unity 2022.3 en Android.
- [ ] `Assembly-CSharp.dll` parcheado (Mono.Cecil) cargado con HybridCLR en el móvil.
- [ ] Una escena del juego cargada y un shader del juego renderizando en el móvil.
- [ ] Prueba de audio: reproducir un sonido decodificado de un banco FMOD con AudioSource de Unity.

**Salida:** informe con capturas y tiempos; arquitectura confirmada o corregida.

## Fase 2 — Convertidor en el dispositivo

- [ ] Binario .NET NativeAOT arm64 con el conversor.
- [ ] Empaquetado de assets a bundles de Unity 2022.3.
- [ ] Conversión de texturas (ASTC/ETC2), mallas y referencias.
- [ ] Parches IL del juego (rutas, guardado, offline, hooks).
- [ ] Reanudable, con progreso y borrado opcional de originales.

**Salida:** conversión completa de la copia del juego en un móvil de pruebas.

## Fase 3 — Arranque del juego

- [ ] Bootstrap de escenas y carga de sistemas del juego.
- [ ] Neutralizar Steamworks / Epic Online Services / Unity Services / Purchasing.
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
