# Prepara el proyecto anfitrion Unity (host/) para Unity 2020.3.49f1.
# - Descarga HybridCLR v8.15.0 (rama 8.x, necesaria para Unity 2020.3) en host/Packages/com.code-philosophy.hybridclr
# - No descarga el juego ni modifica archivos del juego.
param(
    [string]$RepoRoot = (Split-Path -Parent $PSScriptRoot),
    [string]$HybridClrTag = "v8.15.0"
)

$ErrorActionPreference = "Stop"
$git = "git"
$pkgDir = Join-Path $RepoRoot "host\Packages\com.code-philosophy.hybridclr"

if (-not (Test-Path $pkgDir)) {
    Write-Host "Clonando HybridCLR $HybridClrTag en $pkgDir ..."
    & $git clone --depth 1 --branch $HybridClrTag https://github.com/focus-creative-games/hybridclr_unity.git $pkgDir
    if ($LASTEXITCODE -ne 0) { throw "No se pudo clonar HybridCLR" }
    $gitDir = Join-Path $pkgDir ".git"
    if (Test-Path $gitDir) { Remove-Item $gitDir -Recurse -Force }
} else {
    Write-Host "HybridCLR ya esta presente en $pkgDir"
}

Write-Host "Siguiente paso manual: abrir host/ en Unity 2020.3.49f1 y ejecutar HybridCLR/Installer (o PortSpikeTools.InstallHybridCLR en batchmode)."
