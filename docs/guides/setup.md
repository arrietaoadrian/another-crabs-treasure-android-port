# Entorno de desarrollo

## Lo mínimo para colaborar hoy

- Python 3.8+ (para `tools/inspect_game.py`).
- Una copia legal de *Another Crab's Treasure* en Steam.
- Opcional: `git`, y un editor de texto.

Con eso ya puedes ejecutar la inspección y abrir issues con datos:

```sh
python3 tools/inspect_game.py "/ruta/a/Another Crab's Treasure" --json informe.json
```

El informe contiene nombres, tamaños y firmas; **no** copia archivos del juego. Revisa que no incluya rutas
personales antes de publicarlo (el script no las incluye).

## Para el desarrollo del port (fases posteriores)

Se irá concretando cuando se cierre la Fase 0. Previsión:

- **PC de desarrollo**: Windows con la copia de Steam, Unity Hub + la versión de Unity que use el juego,
  .NET 8 SDK, Android SDK/NDK, ILSpy (`ilspycmd`) y las herramientas de AssetsTools.NET.
- **Móvil Android de pruebas** arm64 con depuración USB (`adb`).
- **Herramientas de inspección**: BepInEx 5 (Mono) y un plugin de volcado de objetos si hace falta.

## Reglas del repositorio

- No subir nunca archivos del juego (DLLs, assets, bancos, shaders, textos, vídeos...).
- Los informes deben contener solo metadatos (nombres, tamaños, hashes si acaso).
- Los parches al código del juego se guardan como reglas (patrón → reemplazo), no como código parcheado.
