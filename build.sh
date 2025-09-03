#!/bin/bash

echo "==============================================="
echo "    Construyendo Image Upscaler Pro"
echo "==============================================="

echo ""
echo "[1/4] Limpiando solution..."
dotnet clean ImageUpscaler.sln --configuration Release

echo ""
echo "[2/4] Restaurando paquetes NuGet..."
dotnet restore ImageUpscaler.sln

echo ""
echo "[3/4] Compilando en modo Release..."
dotnet build ImageUpscaler.sln --configuration Release --no-restore

echo ""
echo "[4/4] Ejecutando pruebas..."
dotnet test tests/ImageUpscaler.Tests/ImageUpscaler.Tests.csproj --configuration Release --no-build --verbosity normal

echo ""
echo "==============================================="
echo "    Build completado exitosamente!"
echo "==============================================="
echo ""
echo "Para ejecutar la aplicacion:"
echo "  dotnet run --project src/ImageUpscaler --configuration Release"
echo ""
echo "Para crear un ejecutable independiente:"
echo "  dotnet publish src/ImageUpscaler --configuration Release -r linux-x64 --self-contained -o ./publish"
echo ""
