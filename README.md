# Image Upscaler Pro

Una aplicación avanzada de upscaling de imágenes que utiliza modelos de inteligencia artificial para mejorar la calidad y resolución de imágenes.

## Características Principales

### 🚀 Tecnologías Utilizadas
- **OpenCVSharp**: Procesamiento avanzado de imágenes
- **ONNX Runtime**: Ejecución de modelos de IA con aceleración GPU/CPU
- **WPF + Material Design**: Interfaz moderna y atractiva
- **.NET 8**: Rendimiento optimizado y compatibilidad multiplataforma

### 🎯 Algoritmos Soportados
- **Real-ESRGAN x2/x4**: Modelo de última generación para upscaling realista
- **ESRGAN x4**: Enhanced Super-Resolution GAN
- **EDSR x2/x4**: Enhanced Deep Super-Resolution

### ✨ Características
- **Aceleración GPU**: Soporte para CUDA cuando esté disponible
- **Procesamiento por Tiles**: Manejo eficiente de imágenes grandes
- **Preprocesamiento Inteligente**: Filtros de mejora automática
- **Postprocesamiento**: Corrección de color y reducción de artefactos
- **Múltiples Formatos**: PNG, JPEG, TIFF, BMP, WebP
- **Vista Previa en Tiempo Real**: Visualización antes y después
- **Procesamiento por Lotes**: Múltiples imágenes simultáneamente
- **Registro Detallado**: Seguimiento completo del proceso

## Instalación

### Prerrequisitos
- Windows 10/11 (64-bit)
- .NET 8 Runtime
- Al menos 4GB de RAM
- GPU compatible con CUDA (opcional, recomendado)

### Instalación desde Código Fuente

1. **Clonar el repositorio**:
   ```bash
   git clone https://github.com/tu-usuario/image-upscaler-pro.git
   cd image-upscaler-pro
   ```

2. **Restaurar dependencias**:
   ```bash
   dotnet restore
   ```

3. **Compilar la aplicación**:
   ```bash
   dotnet build --configuration Release
   ```

4. **Ejecutar la aplicación**:
   ```bash
   dotnet run --project src/ImageUpscaler
   ```

## Uso

### Upscaling Simple
1. Abre la aplicación
2. Haz clic en "Explorar" para seleccionar una imagen
3. Elige el algoritmo y configuraciones deseadas
4. Haz clic en "INICIAR UPSCALE"
5. Espera a que termine el procesamiento
6. ¡Tu imagen mejorada estará lista!

### Configuraciones Avanzadas

#### Algoritmos Disponibles
- **Real-ESRGAN x2**: Duplica la resolución con calidad photorealista
- **Real-ESRGAN x4**: Cuadruplica la resolución manteniendo detalles
- **ESRGAN x4**: Excelente para imágenes artísticas y animadas
- **EDSR x2/x4**: Rápido y eficiente, ideal para imágenes naturales

#### Parámetros de Configuración
- **Usar GPU**: Activa la aceleración por GPU (requiere CUDA)
- **Tamaño de Tile**: Ajusta según tu memoria disponible (256-1024px)
- **Preprocesamiento**: Mejora automática antes del upscaling
- **Postprocesamiento**: Refinamiento después del upscaling
- **Calidad JPEG**: Control de compresión para archivos JPEG (50-100%)

### Procesamiento por Lotes
1. Ve a "Procesamiento por Lotes"
2. Selecciona carpeta de entrada y salida
3. Configura las opciones de procesamiento
4. Inicia el procesamiento masivo

## Arquitectura del Software

### Estructura del Proyecto
```
src/
├── ImageUpscaler.Core/           # Lógica de negocio y servicios
│   ├── Interfaces/              # Contratos e interfaces
│   ├── Models/                  # Modelos de datos
│   └── Services/                # Implementaciones
│       ├── OnnxImageUpscaler.cs # Motor principal de upscaling
│       ├── OpenCvImageProcessor.cs # Procesamiento de imágenes
│       └── ModelManager.cs      # Gestión de modelos IA
├── ImageUpscaler/               # Aplicación WPF
│   ├── ViewModels/             # MVVM ViewModels
│   ├── Views/                  # Interfaces de usuario
│   └── App.xaml.cs            # Configuración de la aplicación
tests/
└── ImageUpscaler.Tests/        # Pruebas unitarias
docs/                           # Documentación
```

### Patrones de Diseño Utilizados
- **MVVM (Model-View-ViewModel)**: Separación clara de responsabilidades
- **Dependency Injection**: Gestión de dependencias con .NET DI
- **Repository Pattern**: Abstracción del acceso a modelos
- **Strategy Pattern**: Algoritmos intercambiables de upscaling
- **Observer Pattern**: Notificación de progreso en tiempo real

## Desarrollo

### Configuración del Entorno
1. Visual Studio 2022 o VS Code
2. .NET 8 SDK
3. Git

### Ejecutar Pruebas
```bash
dotnet test
```

### Compilación de Release
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

## Solución de Problemas

### Error de GPU
- Verifica que tengas drivers NVIDIA actualizados
- Instala CUDA Toolkit 11.8 o superior
- Desactiva "Usar GPU" si tienes problemas

### Modelos No Descargan
- Verifica tu conexión a internet
- Algunos modelos son grandes (50-70MB)
- Revisa el log para errores específicos

### Memoria Insuficiente
- Reduce el tamaño de tile (256-512px)
- Cierra otras aplicaciones
- Considera usar CPU en lugar de GPU para imágenes muy grandes

### Calidad de Salida Baja
- Prueba diferentes algoritmos
- Activa preprocesamiento y postprocesamiento
- Ajusta la calidad JPEG si usas ese formato

## Contribución

Las contribuciones son bienvenidas! Por favor:
1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/amazing-feature`)
3. Commit tus cambios (`git commit -m 'Add amazing feature'`)
4. Push a la rama (`git push origin feature/amazing-feature`)
5. Abre un Pull Request

## Licencia

Este proyecto está licenciado bajo la MIT License - ver el archivo [LICENSE](LICENSE) para detalles.

## Agradecimientos

- **Real-ESRGAN Team**: Por el excelente modelo de upscaling
- **OpenCV Community**: Por las herramientas de procesamiento de imágenes
- **Microsoft**: Por .NET y ONNX Runtime
- **Material Design**: Por los hermosos componentes de UI

## Soporte

Si encuentras algún problema o tienes sugerencias:
- Abre un [Issue](https://github.com/tu-usuario/image-upscaler-pro/issues)
- Consulta la [documentación](docs/)
- Contacta al equipo de desarrollo

---

**¡Transforma tus imágenes con el poder de la IA!** 🎨✨
