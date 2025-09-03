using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using ImageUpscaler.Core.Interfaces;
using ImageUpscaler.Core.Models;
using Microsoft.Extensions.Logging;

namespace ImageUpscaler.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IImageUpscaler _imageUpscaler;
    private readonly ILogger<MainViewModel> _logger;
    private CancellationTokenSource? _cancellationTokenSource;

    [ObservableProperty]
    private string? _inputImagePath;

    [ObservableProperty]
    private string? _outputImagePath;

    [ObservableProperty]
    private UpscaleAlgorithm _selectedAlgorithm = UpscaleAlgorithm.RealESRGAN_x4;

    [ObservableProperty]
    private ImageFormat _selectedFormat = ImageFormat.PNG;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private string _progressText = string.Empty;

    [ObservableProperty]
    private bool _useGpu = true;

    [ObservableProperty]
    private int _tileSize = 512;

    [ObservableProperty]
    private int _jpegQuality = 95;

    [ObservableProperty]
    private bool _preprocessImage = true;

    [ObservableProperty]
    private bool _postprocessImage = true;

    [ObservableProperty]
    private UpscaleResult? _lastResult;

    [ObservableProperty]
    private string? _previewImagePath;

    public ObservableCollection<UpscaleAlgorithm> AvailableAlgorithms { get; }
    public ObservableCollection<ImageFormat> AvailableFormats { get; }
    public ObservableCollection<string> ProcessingLog { get; }

    public MainViewModel(IImageUpscaler imageUpscaler, ILogger<MainViewModel> logger)
    {
        _imageUpscaler = imageUpscaler ?? throw new ArgumentNullException(nameof(imageUpscaler));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        AvailableAlgorithms = new ObservableCollection<UpscaleAlgorithm>(
            _imageUpscaler.GetAvailableAlgorithms());
        
        AvailableFormats = new ObservableCollection<ImageFormat>(
            Enum.GetValues<ImageFormat>());
        
        ProcessingLog = new ObservableCollection<string>();
    }

    [RelayCommand]
    private void SelectInputImage()
    {
        var openFileDialog = new OpenFileDialog
        {
            Title = "Seleccionar imagen para upscale",
            Filter = "Imágenes (*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.webp|Todos los archivos (*.*)|*.*",
            FilterIndex = 1
        };

        if (openFileDialog.ShowDialog() == true)
        {
            InputImagePath = openFileDialog.FileName;
            
            // Sugerir ruta de salida
            var directory = Path.GetDirectoryName(InputImagePath);
            var filenameWithoutExt = Path.GetFileNameWithoutExtension(InputImagePath);
            var extension = GetFileExtension(SelectedFormat);
            var scale = GetScaleFactor(SelectedAlgorithm);
            
            OutputImagePath = Path.Combine(directory!, $"{filenameWithoutExt}_upscaled_x{scale}{extension}");
            
            // Establecer como preview
            PreviewImagePath = InputImagePath;
            
            LogMessage($"Imagen seleccionada: {Path.GetFileName(InputImagePath)}");
        }
    }

    [RelayCommand]
    private void SelectOutputPath()
    {
        var saveFileDialog = new SaveFileDialog
        {
            Title = "Guardar imagen upscaled",
            Filter = GetSaveFilter(SelectedFormat),
            FilterIndex = 1
        };

        if (!string.IsNullOrEmpty(InputImagePath))
        {
            var directory = Path.GetDirectoryName(InputImagePath);
            var filenameWithoutExt = Path.GetFileNameWithoutExtension(InputImagePath);
            var extension = GetFileExtension(SelectedFormat);
            var scale = GetScaleFactor(SelectedAlgorithm);
            
            saveFileDialog.InitialDirectory = directory;
            saveFileDialog.FileName = $"{filenameWithoutExt}_upscaled_x{scale}{extension}";
        }

        if (saveFileDialog.ShowDialog() == true)
        {
            OutputImagePath = saveFileDialog.FileName;
            LogMessage($"Ruta de salida: {Path.GetFileName(OutputImagePath)}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanStartUpscale))]
    private async Task StartUpscaleAsync()
    {
        if (string.IsNullOrEmpty(InputImagePath) || string.IsNullOrEmpty(OutputImagePath))
            return;

        IsProcessing = true;
        Progress = 0;
        ProgressText = "Iniciando...";
        _cancellationTokenSource = new CancellationTokenSource();

        try
        {
            LogMessage("=== Iniciando proceso de upscale ===");
            LogMessage($"Algoritmo: {SelectedAlgorithm}");
            LogMessage($"Formato de salida: {SelectedFormat}");
            LogMessage($"Usando GPU: {UseGpu}");

            var options = new UpscaleOptions
            {
                Algorithm = SelectedAlgorithm,
                OutputFormat = SelectedFormat,
                UseGpu = UseGpu,
                TileSize = TileSize,
                JpegQuality = JpegQuality,
                PreprocessImage = PreprocessImage,
                PostprocessImage = PostprocessImage
            };

            var progress = new Progress<ProcessingProgress>(UpdateProgress);

            LastResult = await _imageUpscaler.UpscaleImageAsync(
                InputImagePath,
                OutputImagePath,
                options,
                progress,
                _cancellationTokenSource.Token);

            if (LastResult.Success)
            {
                ProgressText = "¡Completado!";
                Progress = 100;
                PreviewImagePath = OutputImagePath;

                LogMessage("=== Proceso completado exitosamente ===");
                LogMessage($"Tiempo de procesamiento: {LastResult.ProcessingTime:mm\\:ss\\.fff}");
                LogMessage($"Tamaño original: {LastResult.OriginalWidth}x{LastResult.OriginalHeight}");
                LogMessage($"Tamaño final: {LastResult.UpscaledWidth}x{LastResult.UpscaledHeight}");
                LogMessage($"Tamaño archivo entrada: {FormatFileSize(LastResult.InputFileSize)}");
                LogMessage($"Tamaño archivo salida: {FormatFileSize(LastResult.OutputFileSize)}");

                MessageBox.Show(
                    $"¡Imagen procesada exitosamente!\n\n" +
                    $"Tiempo: {LastResult.ProcessingTime:mm\\:ss\\.fff}\n" +
                    $"Resolución: {LastResult.OriginalWidth}x{LastResult.OriginalHeight} → {LastResult.UpscaledWidth}x{LastResult.UpscaledHeight}\n" +
                    $"Archivo guardado en: {OutputImagePath}",
                    "Upscale Completado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                ProgressText = "Error en el procesamiento";
                LogMessage($"ERROR: {LastResult.ErrorMessage}");

                MessageBox.Show(
                    $"Error durante el procesamiento:\n{LastResult.ErrorMessage}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        catch (OperationCanceledException)
        {
            ProgressText = "Cancelado";
            LogMessage("Proceso cancelado por el usuario");
        }
        catch (Exception ex)
        {
            ProgressText = "Error";
            LogMessage($"ERROR INESPERADO: {ex.Message}");
            _logger.LogError(ex, "Unexpected error during upscaling");

            MessageBox.Show(
                $"Error inesperado:\n{ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            IsProcessing = false;
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    [RelayCommand(CanExecute = nameof(CanCancelUpscale))]
    private void CancelUpscale()
    {
        _cancellationTokenSource?.Cancel();
        LogMessage("Cancelando proceso...");
    }

    [RelayCommand]
    private void OpenOutputFolder()
    {
        if (string.IsNullOrEmpty(OutputImagePath) || !File.Exists(OutputImagePath))
            return;

        var directory = Path.GetDirectoryName(OutputImagePath);
        if (!string.IsNullOrEmpty(directory))
        {
            System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{OutputImagePath}\"");
        }
    }

    [RelayCommand]
    private void ClearLog()
    {
        ProcessingLog.Clear();
    }

    private bool CanStartUpscale() => 
        !IsProcessing && 
        !string.IsNullOrEmpty(InputImagePath) && 
        !string.IsNullOrEmpty(OutputImagePath) &&
        File.Exists(InputImagePath);

    private bool CanCancelUpscale() => IsProcessing;

    private void UpdateProgress(ProcessingProgress progress)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            Progress = progress.PercentComplete;
            ProgressText = $"{progress.CurrentOperation} ({progress.CurrentStep}/{progress.TotalSteps})";
            LogMessage($"[{progress.CurrentStep}/{progress.TotalSteps}] {progress.CurrentOperation}");
        });
    }

    private void LogMessage(string message)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            ProcessingLog.Add($"[{timestamp}] {message}");
            
            // Mantener solo los últimos 100 mensajes
            while (ProcessingLog.Count > 100)
                ProcessingLog.RemoveAt(0);
        });
    }

    partial void OnSelectedAlgorithmChanged(UpscaleAlgorithm value)
    {
        UpdateOutputPath();
    }

    partial void OnSelectedFormatChanged(ImageFormat value)
    {
        UpdateOutputPath();
    }

    private void UpdateOutputPath()
    {
        if (!string.IsNullOrEmpty(InputImagePath))
        {
            var directory = Path.GetDirectoryName(InputImagePath);
            var filenameWithoutExt = Path.GetFileNameWithoutExtension(InputImagePath);
            var extension = GetFileExtension(SelectedFormat);
            var scale = GetScaleFactor(SelectedAlgorithm);
            
            OutputImagePath = Path.Combine(directory!, $"{filenameWithoutExt}_upscaled_x{scale}{extension}");
        }
    }

    private string GetFileExtension(ImageFormat format)
    {
        return format switch
        {
            ImageFormat.PNG => ".png",
            ImageFormat.JPEG => ".jpg",
            ImageFormat.TIFF => ".tiff",
            ImageFormat.BMP => ".bmp",
            ImageFormat.WEBP => ".webp",
            _ => ".png"
        };
    }

    private int GetScaleFactor(UpscaleAlgorithm algorithm)
    {
        return algorithm switch
        {
            UpscaleAlgorithm.RealESRGAN_x2 or UpscaleAlgorithm.EDSR_x2 => 2,
            UpscaleAlgorithm.RealESRGAN_x4 or UpscaleAlgorithm.ESRGAN_x4 or UpscaleAlgorithm.EDSR_x4 => 4,
            _ => 4
        };
    }

    private string GetSaveFilter(ImageFormat format)
    {
        return format switch
        {
            ImageFormat.PNG => "PNG (*.png)|*.png",
            ImageFormat.JPEG => "JPEG (*.jpg)|*.jpg",
            ImageFormat.TIFF => "TIFF (*.tiff)|*.tiff",
            ImageFormat.BMP => "BMP (*.bmp)|*.bmp",
            ImageFormat.WEBP => "WebP (*.webp)|*.webp",
            _ => "PNG (*.png)|*.png"
        };
    }

    private static string FormatFileSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB" };
        int counter = 0;
        decimal number = bytes;
        while (Math.Round(number / 1024) >= 1)
        {
            number /= 1024;
            counter++;
        }
        return $"{number:n1} {suffixes[counter]}";
    }
}
