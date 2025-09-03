# Build script para Image Upscaler Pro
param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $false,
    [switch]$RunTests = $true,
    [switch]$CreatePackage = $false
)

Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "    Construyendo Image Upscaler Pro" -ForegroundColor Cyan
Write-Host "===============================================" -ForegroundColor Cyan

$ErrorActionPreference = "Stop"

try {
    # Verificar que dotnet esté instalado
    $dotnetVersion = dotnet --version
    Write-Host "Usando .NET version: $dotnetVersion" -ForegroundColor Green

    # Paso 1: Limpiar
    Write-Host "`n[1/5] Limpiando solution..." -ForegroundColor Yellow
    dotnet clean ImageUpscaler.sln --configuration $Configuration

    # Paso 2: Restaurar
    Write-Host "`n[2/5] Restaurando paquetes NuGet..." -ForegroundColor Yellow
    dotnet restore ImageUpscaler.sln

    # Paso 3: Compilar
    Write-Host "`n[3/5] Compilando en modo $Configuration..." -ForegroundColor Yellow
    dotnet build ImageUpscaler.sln --configuration $Configuration --no-restore

    # Paso 4: Ejecutar pruebas (opcional)
    if ($RunTests) {
        Write-Host "`n[4/5] Ejecutando pruebas..." -ForegroundColor Yellow
        dotnet test tests/ImageUpscaler.Tests/ImageUpscaler.Tests.csproj --configuration $Configuration --no-build --verbosity normal
    }
    else {
        Write-Host "`n[4/5] Saltando pruebas..." -ForegroundColor Yellow
    }

    # Paso 5: Crear paquete (opcional)
    if ($CreatePackage) {
        Write-Host "`n[5/5] Creando paquete de distribución..." -ForegroundColor Yellow
        $publishArgs = @(
            "src/ImageUpscaler"
            "--configuration", $Configuration
            "--runtime", $Runtime
            "--output", "./publish"
            "--verbosity", "minimal"
        )
        
        if ($SelfContained) {
            $publishArgs += "--self-contained"
        }
        else {
            $publishArgs += "--no-self-contained"
        }
        
        dotnet publish @publishArgs
        
        Write-Host "Paquete creado en: ./publish" -ForegroundColor Green
    }
    else {
        Write-Host "`n[5/5] Saltando creación de paquete..." -ForegroundColor Yellow
    }

    Write-Host "`n===============================================" -ForegroundColor Green
    Write-Host "    Build completado exitosamente!" -ForegroundColor Green
    Write-Host "===============================================" -ForegroundColor Green

    Write-Host "`nComandos útiles:" -ForegroundColor Cyan
    Write-Host "  Ejecutar aplicación:" -ForegroundColor White
    Write-Host "    dotnet run --project src/ImageUpscaler --configuration $Configuration" -ForegroundColor Gray
    Write-Host "  Crear paquete independiente:" -ForegroundColor White
    Write-Host "    ./build.ps1 -CreatePackage -SelfContained" -ForegroundColor Gray
    Write-Host "  Solo compilar sin pruebas:" -ForegroundColor White
    Write-Host "    ./build.ps1 -RunTests:$false" -ForegroundColor Gray

}
catch {
    Write-Host "`n===============================================" -ForegroundColor Red
    Write-Host "    ERROR EN EL BUILD!" -ForegroundColor Red
    Write-Host "===============================================" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host "`nPresiona cualquier tecla para continuar..."
$Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown") | Out-Null
