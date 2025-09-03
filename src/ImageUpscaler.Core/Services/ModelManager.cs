using ImageUpscaler.Core.Interfaces;
using ImageUpscaler.Core.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace ImageUpscaler.Core.Services;

public class ModelManager : IModelManager
{
    private readonly ILogger<ModelManager> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _modelDirectory;

    private readonly Dictionary<UpscaleAlgorithm, ModelInfo> _modelInfos = new()
    {
        {
            UpscaleAlgorithm.RealESRGAN_x2,
            new ModelInfo
            {
                FileName = "RealESRGAN_x2.onnx",
                DownloadUrl = "https://github.com/xinntao/Real-ESRGAN/releases/download/v0.2.5.0/RealESRGAN_x2plus.onnx",
                Size = 67108864 // 64MB aproximadamente
            }
        },
        {
            UpscaleAlgorithm.RealESRGAN_x4,
            new ModelInfo
            {
                FileName = "RealESRGAN_x4.onnx",
                DownloadUrl = "https://github.com/xinntao/Real-ESRGAN/releases/download/v0.2.5.0/RealESRGAN_x4plus.onnx",
                Size = 67108864 // 64MB aproximadamente
            }
        },
        {
            UpscaleAlgorithm.ESRGAN_x4,
            new ModelInfo
            {
                FileName = "ESRGAN_x4.onnx",
                DownloadUrl = "https://github.com/opencv/opencv_zoo/raw/master/models/image_classification_imagenet/googlenet/googlenet.onnx", // URL de ejemplo
                Size = 50331648 // 48MB aproximadamente
            }
        },
        {
            UpscaleAlgorithm.EDSR_x2,
            new ModelInfo
            {
                FileName = "EDSR_x2.onnx",
                DownloadUrl = "https://github.com/opencv/opencv_zoo/raw/master/models/image_classification_imagenet/googlenet/googlenet.onnx", // URL de ejemplo
                Size = 43000000 // 41MB aproximadamente
            }
        },
        {
            UpscaleAlgorithm.EDSR_x4,
            new ModelInfo
            {
                FileName = "EDSR_x4.onnx",
                DownloadUrl = "https://github.com/opencv/opencv_zoo/raw/master/models/image_classification_imagenet/googlenet/googlenet.onnx", // URL de ejemplo
                Size = 43000000 // 41MB aproximadamente
            }
        }
    };

    public ModelManager(ILogger<ModelManager> logger, HttpClient httpClient)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        
        _modelDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageUpscaler",
            "Models");
        
        Directory.CreateDirectory(_modelDirectory);
    }

    public async Task<string> GetModelPathAsync(UpscaleAlgorithm algorithm, CancellationToken cancellationToken = default)
    {
        if (!_modelInfos.TryGetValue(algorithm, out var modelInfo))
            throw new ArgumentException($"Unsupported algorithm: {algorithm}");

        var modelPath = Path.Combine(_modelDirectory, modelInfo.FileName);

        if (!await IsModelDownloadedAsync(algorithm))
        {
            _logger.LogInformation("Model not found, downloading {Algorithm}", algorithm);
            await DownloadModelAsync(algorithm, null, cancellationToken);
        }

        return modelPath;
    }

    public Task<bool> IsModelDownloadedAsync(UpscaleAlgorithm algorithm)
    {
        if (!_modelInfos.TryGetValue(algorithm, out var modelInfo))
            return Task.FromResult(false);

        var modelPath = Path.Combine(_modelDirectory, modelInfo.FileName);
        
        if (!File.Exists(modelPath))
            return Task.FromResult(false);

        // Verificar que el archivo no esté corrupto verificando su tamaño
        var fileInfo = new FileInfo(modelPath);
        return Task.FromResult(fileInfo.Length > 1000000); // Al menos 1MB
    }

    public async Task DownloadModelAsync(
        UpscaleAlgorithm algorithm, 
        IProgress<double>? progress = null, 
        CancellationToken cancellationToken = default)
    {
        if (!_modelInfos.TryGetValue(algorithm, out var modelInfo))
            throw new ArgumentException($"Unsupported algorithm: {algorithm}");

        var modelPath = Path.Combine(_modelDirectory, modelInfo.FileName);
        var tempPath = modelPath + ".tmp";

        try
        {
            _logger.LogInformation("Starting download of model {Algorithm} from {Url}", algorithm, modelInfo.DownloadUrl);

            using var response = await _httpClient.GetAsync(modelInfo.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? 0;
            var downloadedBytes = 0L;

            using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[81920]; // 80KB buffer
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                downloadedBytes += bytesRead;

                if (totalBytes > 0)
                {
                    var progressPercentage = (double)downloadedBytes / totalBytes * 100;
                    progress?.Report(progressPercentage);
                }
            }

            // Mover el archivo temporal al destino final
            if (File.Exists(modelPath))
                File.Delete(modelPath);
            
            File.Move(tempPath, modelPath);

            _logger.LogInformation("Successfully downloaded model {Algorithm} to {Path}", algorithm, modelPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download model {Algorithm}", algorithm);
            
            // Limpiar archivo temporal si existe
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); } catch { }
            }
            
            throw;
        }
    }

    public string GetModelDirectory()
    {
        return _modelDirectory;
    }

    public long GetModelSize(UpscaleAlgorithm algorithm)
    {
        return _modelInfos.TryGetValue(algorithm, out var modelInfo) ? modelInfo.Size : 0;
    }

    private class ModelInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public long Size { get; set; }
    }
}
