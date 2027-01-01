# Entorno de desarrollo

## Lo mínimo para colaborar hoy

- Python 3.8+ (para `tools/inspect_game.py`).
- Una copia legal de *Another Crab's Treasure* para PC (Steam o Epic Games Store). Si la tienes en Epic y
  quieres descargarla directamente en el móvil (o en un PC sin launcher), sigue
  [`descargar-copia-pc.md`](descargar-copia-pc.md).
- Opcional: `git`, y un editor de texto.

Con eso ya puedes ejecutar la inspección y abrir issues con datos:

```sh
python3 tools/inspect_game.py "/ruta/a/Another Crab's Treasure" --json informe.json
```

El informe contiene nombres, tamaños y firmas; **no** copia archivos del juego. Revisa que no incluya rutas
personales antes de publicarlo (el script no las incluye).

Si lo que tienes es la versión de **Nintendo Switch** (archivos `.nsp`), puedes obtener solo sus metadatos con:

```sh
python3 tools/inspect_nsp.py "/ruta/carpeta con los NSP" --json informe_nsp.json
```

Ese script no usa claves ni extrae contenido. Ten en cuenta que la ruta de port planificada necesita la copia
de **PC** (Steam o Epic Games Store; ver `docs/knowledge/switch-nsp.md`).

## Para el desarrollo del port (fases posteriores)

Se irá concretando cuando se cierre la Fase 0. Previsión:

- **PC de desarrollo**: Windows/Linux/macOS con la copia de PC (Steam o Epic), Unity Hub + **Unity 2020.3.49f1**
  con módulo Android (ver D3), .NET 8 SDK, Android SDK/NDK, ILSpy (`ilspycmd`) y las herramientas de
  AssetsTools.NET.
- La copia de Epic inspeccionada es la build Windows `2.0.000.4.7` (Unity 2020.3.49f1, Mono, Steamworks + EOS).
- **Móvil Android de pruebas** arm64 con depuración USB (`adb`).
- **Herramientas de inspección**: BepInEx 5 (Mono) y un plugin de volcado de objetos si hace falta.

## Reglas del repositorio

- No subir nunca archivos del juego (DLLs, assets, bancos, shaders, textos, vídeos...).
- No subir tokens de Epic/Steam, códigos de autorización, `credentials.json` ni claves.
- Los informes deben contener solo metadatos (nombres, tamaños, hashes si acaso).
- Los parches al código del juego se guardan como reglas (patrón → reemplazo), no como código parcheado.
