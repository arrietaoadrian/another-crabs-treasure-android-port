# Descargar tu copia de PC desde Epic Games Store (en el móvil o PC)

Esta guía explica cómo descargar **tu propia copia** de *Another Crab's Treasure* de Epic Games Store usando
[Legendary](https://github.com/derrod/legendary), un cliente open-source de Epic para línea de comandos.

Es el mismo tipo de flujo que usa [GameNative](https://github.com/utkarshdalal/GameNative) para su integración
de Epic: OAuth oficial de Epic con las credenciales públicas de cliente de Legendary, consulta del manifiesto
en la API de Epic y descarga de los chunks desde su CDN. Legendary se eligió aquí porque funciona en Termux
sin interfaz gráfica.

> **Legal y seguridad**
> - Usa solo **tu cuenta** y tu copia comprada del juego.
> - No compartas tu contraseña, tu código de autorización ni los tokens que guarda Legendary.
> - El código de autorización de Epic es de un solo uso y caduca en pocos minutos.
> - Legendary guarda los tokens en tu carpeta de configuración de usuario, **fuera** de este repositorio.
> - Nunca subas al repositorio archivos del juego, bancos, DLLs, tokens ni `credentials.json`.

## 1. Instalar Legendary en Termux

```sh
python3 -m venv ~/legendary-venv
~/legendary-venv/bin/pip install --upgrade pip legendary-gl
~/legendary-venv/bin/legendary --version
```

## 2. Iniciar sesión en Epic

```sh
~/legendary-venv/bin/legendary auth --disable-webview
```

Legendary abrirá (o te dará la URL de) la página de inicio de sesión de Epic. Inicia sesión con tu cuenta.
Al terminar, Epic muestra un JSON con `authorizationCode`; pega el JSON completo o solo el valor del código
cuando Legendary lo pida. El proceso debe ser rápido porque el código caduca.

Si la sesión ya está iniciada en el navegador, volver a abrir la URL de login suele generar un código nuevo
casi al instante.

Comprobar la sesión:

```sh
~/legendary-venv/bin/legendary status
```

## 3. Localizar el juego

```sh
~/legendary-venv/bin/legendary list | grep -i "Crab"
```

En la build inspeccionada el App Name de Epic es `0d81d900e1214163ae4e765c4d8fe913` (puede cambiar si Epic
publica otra build; usa el que devuelva `legendary list`).

```sh
~/legendary-venv/bin/legendary info 0d81d900e1214163ae4e765c4d8fe913 --json
```

Datos observados para la build `2.0.000.4.7` (Windows):

- 530 archivos, 8.023 chunks.
- Descarga comprimida: ~3,2 GiB.
- Instalado: 8.426.356.588 bytes (~7,9 GB / 7,85 GiB).
- `launch_exe` del manifiesto: `EOSBootstrapper.exe` (lanza `AnotherCrabsTreasure.exe`).

## 4. Descargar e instalar

En Termux, con el almacenamiento compartido ya enlazado (`termux-setup-storage` si hace falta):

```sh
~/legendary-venv/bin/legendary -y install 0d81d900e1214163ae4e765c4d8fe913 \
  --base-path "$HOME/storage/downloads" \
  --game-folder "Another Crab's Treasure PC" \
  --max-shared-memory 512 \
  --max-workers 8 \
  --disable-sdl
```

- Ajusta `--max-workers` según el móvil (8 funcionó en el dispositivo de prueba; 16 es el máximo por defecto).
- El juego se instala en `Descargas/Another Crab's Treasure PC/`.
- Legendary se puede reanudar si se interrumpe; también admite `--prefix` o `--exclude` para descargar solo
  una parte, aunque para el port interesa la copia completa.
- En un PC, los comandos son los mismos sin el entorno de Termux.

## 5. Verificar la copia

```sh
python3 tools/inspect_game.py "$HOME/storage/downloads/Another Crab's Treasure PC" --json informe.json
```

Resultado esperado: Unity **2020.3.49f1**, backend **Mono**, 166 DLLs gestionadas, 83 niveles, 83
`sharedassets`, 142 `.resS`, 2 bancos FMOD en `StreamingAssets` y plugins nativos EOS/Steamworks/FMOD/Rewired.

## Notas

- La build de Epic es de Windows; no se puede ejecutar en Android directamente. Este proyecto usa sus archivos
  como entrada para el port (ver `docs/DECISIONS.md`).
- Los NSP de Nintendo Switch no se descargan por este flujo y no sustituyen a la copia de PC.
- Los tokens de Epic caducan y se renuevan solos mientras uses Legendary; si se invalidan, ejecuta
  `legendary auth --delete` y repite el paso 2.
