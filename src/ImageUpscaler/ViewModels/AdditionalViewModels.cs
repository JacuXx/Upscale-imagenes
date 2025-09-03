using CommunityToolkit.Mvvm.ComponentModel;
using System.IO;

namespace ImageUpscaler.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private string _modelDirectory = string.Empty;

    [ObservableProperty]
    private bool _enableGpuAcceleration = true;

    [ObservableProperty]
    private int _maxConcurrentProcesses = 1;

    [ObservableProperty]
    private bool _autoCheckForUpdates = true;

    [ObservableProperty]
    private bool _preserveExifData = false;

    [ObservableProperty]
    private bool _createBackups = true;

    [ObservableProperty]
    private string _defaultOutputFormat = "PNG";

    public SettingsViewModel()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        // Cargar configuraciones desde archivo o registro
        // Por ahora usamos valores por defecto
        ModelDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageUpscaler",
            "Models");
    }

    public void SaveSettings()
    {
        // Guardar configuraciones
        // Implementar persistencia de configuración
    }
}

public partial class BatchProcessingViewModel : ObservableObject
{
    [ObservableProperty]
    private string _inputDirectory = string.Empty;

    [ObservableProperty]
    private string _outputDirectory = string.Empty;

    [ObservableProperty]
    private bool _includeSubdirectories = true;

    [ObservableProperty]
    private bool _isProcessing = false;

    [ObservableProperty]
    private int _totalFiles = 0;

    [ObservableProperty]
    private int _processedFiles = 0;

    [ObservableProperty]
    private double _overallProgress = 0;

    public BatchProcessingViewModel()
    {
        // Inicialización
    }
}
