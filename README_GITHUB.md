# 🎨 Image Upscaler Pro

[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![OpenCV](https://img.shields.io/badge/OpenCV-4.9-blue.svg)](https://opencv.org/)
[![ONNX Runtime](https://img.shields.io/badge/ONNX%20Runtime-1.16-green.svg)](https://onnxruntime.ai/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Build Status](https://img.shields.io/badge/Build-Passing-brightgreen.svg)]()

Una aplicación profesional de upscaling de imágenes que utiliza **modelos de inteligencia artificial avanzados** para mejorar la calidad y resolución de imágenes con resultados sorprendentes.

## ✨ Características Principales

### 🧠 **Algoritmos de IA Estado del Arte**
- **Real-ESRGAN x2/x4**: Modelo de última generación para upscaling fotorealista
- **ESRGAN x4**: Enhanced Super-Resolution GAN para imágenes artísticas
- **EDSR x2/x4**: Enhanced Deep Super-Resolution para procesamiento rápido

### ⚡ **Rendimiento Optimizado**
- **Aceleración GPU**: Soporte automático para CUDA cuando esté disponible
- **Procesamiento por Tiles**: Manejo eficiente de imágenes de cualquier tamaño
- **Multi-threading**: Procesamiento paralelo optimizado

### 🎨 **Procesamiento Avanzado**
- **Preprocesamiento Inteligente**: Filtros automáticos de mejora de calidad
- **Postprocesamiento**: Corrección de color y reducción de artefactos
- **Múltiples Formatos**: PNG, JPEG, TIFF, BMP, WebP

### 🖼️ **Interfaz Moderna**
- **Material Design**: Interfaz profesional y atractiva
- **Vista Previa en Tiempo Real**: Comparación antes/después
- **Progreso Detallado**: Seguimiento completo del proceso
- **Registro de Actividad**: Log detallado de todas las operaciones

## 🚀 Instalación Rápida

### Prerrequisitos
- **Windows 10/11** (64-bit)
- **.NET 8 Runtime** ([Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0))
- **4GB RAM mínimo**, 8GB recomendado
- **GPU NVIDIA** (opcional, pero recomendado para mejor rendimiento)

### Clonar y Ejecutar
```bash
# Clonar el repositorio
git clone https://github.com/tu-usuario/image-upscaler-pro.git
cd image-upscaler-pro

# Restaurar dependencias
dotnet restore

# Compilar la aplicación
dotnet build --configuration Release

# Ejecutar la aplicación
dotnet run --project src/ImageUpscaler
```

### Crear Ejecutable Independiente
```bash
# Crear un .exe que no requiere .NET instalado
dotnet publish src/ImageUpscaler -c Release -r win-x64 --self-contained -o ./publish

# Ejecutar el .exe creado
./publish/ImageUpscaler.exe
```

## 📋 Uso de la Aplicación

### 🔰 Proceso Básico
1. **Seleccionar imagen**: Click en "Explorar" y elige tu imagen
2. **Configurar algoritmo**: Elige Real-ESRGAN x4 para mejores resultados
3. **Ajustar opciones**: Activa GPU si está disponible
4. **Iniciar upscale**: Click en "INICIAR UPSCALE"
5. **Ver resultado**: La imagen mejorada se mostrará automáticamente

### ⚙️ Configuraciones Recomendadas

| Tipo de Imagen | Algoritmo | Formato | GPU | Calidad |
|----------------|-----------|---------|-----|---------|
| 📸 Fotos realistas | Real-ESRGAN x4 | PNG | ✅ | Máxima |
| 🎨 Arte/Anime | ESRGAN x4 | PNG | ✅ | Máxima |
| ⚡ Procesamiento rápido | EDSR x2 | JPEG 90% | ✅ | Buena |

## 🏗️ Arquitectura del Proyecto

```
src/
├── 📁 ImageUpscaler.Core/        # 🔧 Motor de procesamiento
│   ├── Services/                 # Servicios principales
│   │   ├── OnnxImageUpscaler.cs # 🧠 Motor ONNX + OpenCV
│   │   ├── OpenCvImageProcessor.cs # 🖼️ Procesamiento avanzado
│   │   └── ModelManager.cs      # 📦 Gestión de modelos IA
│   ├── Interfaces/              # 🎯 Contratos bien definidos
│   └── Models/                  # 📊 Modelos de datos
└── 📁 ImageUpscaler/            # 🖥️ Aplicación WPF
    ├── Views/                   # 🎨 Interfaz Material Design
    ├── ViewModels/              # 🎮 Lógica MVVM
    └── App.xaml.cs             # ⚙️ Configuración DI
```

### 🎯 Patrones de Diseño
- **MVVM**: Separación clara de responsabilidades
- **Dependency Injection**: Gestión de dependencias con .NET DI
- **Strategy Pattern**: Algoritmos intercambiables de upscaling
- **Observer Pattern**: Notificación de progreso en tiempo real

## 🧪 Testing

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar con reporte detallado
dotnet test --verbosity normal
```

**Estado actual**: ✅ **16/16 pruebas pasando**

## 🛠️ Desarrollo

### Configuración del Entorno
```bash
# Compilar en modo desarrollo
dotnet build

# Ejecutar en modo watch (recarga automática)
dotnet watch run --project src/ImageUpscaler

# Ejecutar pruebas en modo watch
dotnet watch test
```

### Scripts Automatizados
- **`build.ps1`**: Script de compilación completo para Windows
- **`build.sh`**: Script de compilación para Linux/macOS
- **`build.cmd`**: Script batch simple para Windows

## 📊 Tecnologías Utilizadas

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **.NET** | 8.0 | Framework principal |
| **OpenCVSharp** | 4.9 | Procesamiento de imágenes |
| **ONNX Runtime** | 1.16 | Ejecución de modelos IA |
| **WPF** | .NET 8 | Interfaz de usuario |
| **Material Design** | 4.9 | Componentes UI modernos |
| **xUnit** | 2.6 | Framework de pruebas |

## 🔧 Configuración Avanzada

### GPU/CUDA Setup
1. Instalar [CUDA Toolkit 11.8+](https://developer.nvidia.com/cuda-toolkit)
2. Actualizar drivers NVIDIA
3. Verificar que la aplicación detecte GPU automáticamente

### Personalización de Modelos
Los modelos ONNX se descargan automáticamente en:
```
%LOCALAPPDATA%\ImageUpscaler\Models\
```

## 🤝 Contribuir

¡Las contribuciones son bienvenidas! 

1. **Fork** el proyecto
2. Crea una **rama para tu feature** (`git checkout -b feature/amazing-feature`)
3. **Commit** tus cambios (`git commit -m 'Add amazing feature'`)
4. **Push** a la rama (`git push origin feature/amazing-feature`)
5. Abre un **Pull Request**

### Áreas de Contribución
- 🧠 Nuevos algoritmos de IA
- 🎨 Mejoras en la interfaz
- ⚡ Optimizaciones de rendimiento
- 📚 Documentación
- 🧪 Más pruebas unitarias

## 📈 Roadmap

### 🚀 Próximas Características
- [ ] **Procesamiento por lotes**: Múltiples imágenes simultáneamente
- [ ] **Más algoritmos**: SRCNN, VDSR, SwinIR
- [ ] **Formatos adicionales**: HEIC, AVIF
- [ ] **API REST**: Servicio web para integración
- [ ] **Plugins**: Sistema de extensiones

### 🛠️ Mejoras Técnicas
- [ ] **Paralelización**: Procesamiento multi-thread
- [ ] **Cache inteligente**: Optimización de memoria
- [ ] **Compresión de modelos**: Modelos más pequeños
- [ ] **Soporte multiplataforma**: Linux y macOS

## 📞 Soporte

### 🐛 Reportar Problemas
- Abre un [Issue](https://github.com/tu-usuario/image-upscaler-pro/issues)
- Incluye información del sistema y pasos para reproducir

### 💬 Discusiones
- [Discussions](https://github.com/tu-usuario/image-upscaler-pro/discussions) para preguntas generales
- [Wiki](https://github.com/tu-usuario/image-upscaler-pro/wiki) para documentación detallada

## 📄 Licencia

Este proyecto está licenciado bajo la **MIT License** - ver el archivo [LICENSE](LICENSE) para detalles.

## 🙏 Agradecimientos

- **[Real-ESRGAN Team](https://github.com/xinntao/Real-ESRGAN)**: Por el excelente modelo de upscaling
- **[OpenCV Community](https://opencv.org/)**: Por las herramientas de procesamiento
- **[Microsoft](https://github.com/microsoft/onnxruntime)**: Por ONNX Runtime
- **[Material Design in XAML](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit)**: Por los componentes UI

---

<div align="center">

**¡Transforma tus imágenes con el poder de la IA!** 🎨✨

[⭐ Dale una estrella si te gusta el proyecto](https://github.com/tu-usuario/image-upscaler-pro/stargazers) • [🐛 Reportar un bug](https://github.com/tu-usuario/image-upscaler-pro/issues) • [💡 Solicitar feature](https://github.com/tu-usuario/image-upscaler-pro/issues)

</div>
