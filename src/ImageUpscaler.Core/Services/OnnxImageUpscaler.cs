using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using ImageUpscaler.Core.Interfaces;
using ImageUpscaler.Core.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace ImageUpscaler.Core.Services;

public class OnnxImageUpscaler : IImageUpscaler, IDisposable
{
    private readonly ILogger<OnnxImageUpscaler> _logger;
    private readonly IModelManager _modelManager;
    private readonly IImageProcessor _imageProcessor;
    private readonly ConcurrentDictionary<UpscaleAlgorithm, InferenceSession> _sessions;
    private readonly SessionOptions _sessionOptions;
    private bool _disposed = false;

    public OnnxImageUpscaler(
        ILogger<OnnxImageUpscaler> logger,
        IModelManager modelManager,
        IImageProcessor imageProcessor)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _modelManager = modelManager ?? throw new ArgumentNullException(nameof(modelManager));
        _imageProcessor = imageProcessor ?? throw new ArgumentNullException(nameof(imageProcessor));
        _sessions = new ConcurrentDictionary<UpscaleAlgorithm, InferenceSession>();
        
        _sessionOptions = new SessionOptions();
        _sessionOptions.GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL;
        
        // Configurar proveedores de ejecución
        try
        {
            _sessionOptions.AppendExecutionProvider_CUDA(0);
            _logger.LogInformation("CUDA provider enabled for GPU acceleration");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "CUDA provider not available, falling back to CPU");
            _sessionOptions.AppendExecutionProvider_CPU();
        }
    }

    public async Task<UpscaleResult> UpscaleImageAsync(
        string inputPath,
        string outputPath,
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting image upscale from {InputPath} to {OutputPath}", inputPath, outputPath);
            
            if (!File.Exists(inputPath))
                throw new FileNotFoundException($"Input file not found: {inputPath}");

            var imageData = await File.ReadAllBytesAsync(inputPath, cancellationToken);
            return await UpscaleImageAsync(imageData, outputPath, options, progress, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error upscaling image from {InputPath}", inputPath);
            return new UpscaleResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<UpscaleResult> UpscaleImageAsync(
        byte[] imageData,
        string outputPath,
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        try
        {
            progress?.Report(new ProcessingProgress { CurrentStep = 1, TotalSteps = 6, CurrentOperation = "Validating input" });
            
            if (!_imageProcessor.IsValidImageFormat(imageData))
                throw new ArgumentException("Invalid image format");

            var originalDimensions = _imageProcessor.GetImageDimensions(imageData);
            
            progress?.Report(new ProcessingProgress { CurrentStep = 2, TotalSteps = 6, CurrentOperation = "Loading model" });
            await LoadModelAsync(options.Algorithm, cancellationToken);

            progress?.Report(new ProcessingProgress { CurrentStep = 3, TotalSteps = 6, CurrentOperation = "Preprocessing image" });
            var processedData = options.PreprocessImage 
                ? _imageProcessor.PreprocessImage(imageData, options)
                : imageData;

            progress?.Report(new ProcessingProgress { CurrentStep = 4, TotalSteps = 6, CurrentOperation = "Upscaling image" });
            var upscaledData = await PerformUpscaleAsync(processedData, options, cancellationToken);

            progress?.Report(new ProcessingProgress { CurrentStep = 5, TotalSteps = 6, CurrentOperation = "Postprocessing image" });
            var finalData = options.PostprocessImage 
                ? _imageProcessor.PostprocessImage(upscaledData, options)
                : upscaledData;

            // Convertir al formato de salida deseado
            finalData = _imageProcessor.ConvertImageFormat(finalData, options.OutputFormat, options.JpegQuality);

            progress?.Report(new ProcessingProgress { CurrentStep = 6, TotalSteps = 6, CurrentOperation = "Saving image" });
            
            // Crear directorio de salida si no existe
            var outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            await File.WriteAllBytesAsync(outputPath, finalData, cancellationToken);

            var finalDimensions = _imageProcessor.GetImageDimensions(finalData);
            stopwatch.Stop();

            _logger.LogInformation("Successfully upscaled image in {ProcessingTime}ms", stopwatch.ElapsedMilliseconds);

            return new UpscaleResult
            {
                Success = true,
                OutputPath = outputPath,
                ProcessingTime = stopwatch.Elapsed,
                InputFileSize = imageData.Length,
                OutputFileSize = finalData.Length,
                OriginalWidth = originalDimensions.width,
                OriginalHeight = originalDimensions.height,
                UpscaledWidth = finalDimensions.width,
                UpscaledHeight = finalDimensions.height,
                CompressionRatio = (double)finalData.Length / imageData.Length
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error during image upscaling");
            return new UpscaleResult
            {
                Success = false,
                ErrorMessage = ex.Message,
                ProcessingTime = stopwatch.Elapsed
            };
        }
    }

    public async Task<byte[]> UpscaleImageToMemoryAsync(
        byte[] imageData,
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var tempPath = Path.GetTempFileName();
        try
        {
            var result = await UpscaleImageAsync(imageData, tempPath, options, progress, cancellationToken);
            if (!result.Success)
                throw new InvalidOperationException(result.ErrorMessage);

            return await File.ReadAllBytesAsync(tempPath, cancellationToken);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    private async Task<byte[]> PerformUpscaleAsync(byte[] imageData, UpscaleOptions options, CancellationToken cancellationToken)
    {
        var session = _sessions[options.Algorithm];
        
        using var mat = Mat.ImDecode(imageData, ImreadModes.Color);
        if (mat.Empty())
            throw new ArgumentException("Failed to decode image");

        // Convertir a RGB (ONNX espera RGB, OpenCV usa BGR)
        using var rgbMat = new Mat();
        Cv2.CvtColor(mat, rgbMat, ColorConversionCodes.BGR2RGB);

        // Procesar por tiles si la imagen es muy grande
        if (mat.Width > options.TileSize || mat.Height > options.TileSize)
        {
            return await ProcessLargeImageAsync(rgbMat, session, options, cancellationToken);
        }
        else
        {
            return await ProcessSingleTileAsync(rgbMat, session, options, cancellationToken);
        }
    }

    private async Task<byte[]> ProcessSingleTileAsync(Mat inputMat, InferenceSession session, UpscaleOptions options, CancellationToken cancellationToken)
    {
        // Preparar tensor de entrada
        var inputTensor = PrepareTensorFromMat(inputMat);
        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor("input", inputTensor)
        };

        // Ejecutar inferencia
        using var results = await Task.Run(() => session.Run(inputs), cancellationToken);
        var outputTensor = results.First().AsTensor<float>();

        // Convertir resultado a Mat
        var outputMat = TensorToMat(outputTensor);
        
        // Convertir de vuelta a BGR para OpenCV
        using var bgrMat = new Mat();
        Cv2.CvtColor(outputMat, bgrMat, ColorConversionCodes.RGB2BGR);

        return bgrMat.ImEncode(".png");
    }

    private async Task<byte[]> ProcessLargeImageAsync(Mat inputMat, InferenceSession session, UpscaleOptions options, CancellationToken cancellationToken)
    {
        var tileSize = options.TileSize;
        var padding = options.TilePadding;
        var scale = GetScaleFactor(options.Algorithm);
        
        var outputHeight = inputMat.Height * scale;
        var outputWidth = inputMat.Width * scale;
        
        using var outputMat = new Mat(outputHeight, outputWidth, inputMat.Type());

        var tilesX = (int)Math.Ceiling((double)inputMat.Width / tileSize);
        var tilesY = (int)Math.Ceiling((double)inputMat.Height / tileSize);

        for (int y = 0; y < tilesY; y++)
        {
            for (int x = 0; x < tilesX; x++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var startX = x * tileSize;
                var startY = y * tileSize;
                var endX = Math.Min(startX + tileSize, inputMat.Width);
                var endY = Math.Min(startY + tileSize, inputMat.Height);

                // Extraer tile con padding
                var paddedStartX = Math.Max(0, startX - padding);
                var paddedStartY = Math.Max(0, startY - padding);
                var paddedEndX = Math.Min(inputMat.Width, endX + padding);
                var paddedEndY = Math.Min(inputMat.Height, endY + padding);

                var tileRect = new Rect(paddedStartX, paddedStartY, paddedEndX - paddedStartX, paddedEndY - paddedStartY);
                using var tileMat = new Mat(inputMat, tileRect);

                // Procesar tile
                var inputTensor = PrepareTensorFromMat(tileMat);
                var inputs = new List<NamedOnnxValue>
                {
                    NamedOnnxValue.CreateFromTensor("input", inputTensor)
                };

                using var results = await Task.Run(() => session.Run(inputs), cancellationToken);
                var outputTensor = results.First().AsTensor<float>();
                using var processedTile = TensorToMat(outputTensor);

                // Calcular región sin padding en el tile procesado
                var cropStartX = (startX - paddedStartX) * scale;
                var cropStartY = (startY - paddedStartY) * scale;
                var cropWidth = (endX - startX) * scale;
                var cropHeight = (endY - startY) * scale;

                var cropRect = new Rect(cropStartX, cropStartY, cropWidth, cropHeight);
                using var croppedTile = new Mat(processedTile, cropRect);

                // Copiar al resultado final
                var outputRect = new Rect(startX * scale, startY * scale, cropWidth, cropHeight);
                var outputRoi = new Mat(outputMat, outputRect);
                croppedTile.CopyTo(outputRoi);
            }
        }

        // Convertir de vuelta a BGR
        using var bgrMat = new Mat();
        Cv2.CvtColor(outputMat, bgrMat, ColorConversionCodes.RGB2BGR);

        return bgrMat.ImEncode(".png");
    }

    private DenseTensor<float> PrepareTensorFromMat(Mat mat)
    {
        var height = mat.Height;
        var width = mat.Width;
        var channels = mat.Channels();

        var tensor = new DenseTensor<float>(new[] { 1, channels, height, width });

        unsafe
        {
            var data = (byte*)mat.DataPointer;
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (int c = 0; c < channels; c++)
                    {
                        var pixelIndex = (y * width + x) * channels + c;
                        var tensorIndex = c * height * width + y * width + x;
                        tensor[0, c, y, x] = data[pixelIndex] / 255.0f;
                    }
                }
            }
        }

        return tensor;
    }

    private Mat TensorToMat(Tensor<float> tensor)
    {
        var shape = tensor.Dimensions.ToArray();
        var channels = shape[1];
        var height = shape[2];
        var width = shape[3];

        var mat = new Mat(height, width, MatType.CV_8UC3);

        unsafe
        {
            var data = (byte*)mat.DataPointer;
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (int c = 0; c < channels; c++)
                    {
                        var tensorIndex = c * height * width + y * width + x;
                        var pixelIndex = (y * width + x) * channels + c;
                        var value = Math.Max(0, Math.Min(255, (int)(tensor[0, c, y, x] * 255.0f)));
                        data[pixelIndex] = (byte)value;
                    }
                }
            }
        }

        return mat;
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

    public bool IsModelAvailable(UpscaleAlgorithm algorithm)
    {
        return _sessions.ContainsKey(algorithm) || _modelManager.IsModelDownloadedAsync(algorithm).Result;
    }

    public async Task LoadModelAsync(UpscaleAlgorithm algorithm, CancellationToken cancellationToken = default)
    {
        if (_sessions.ContainsKey(algorithm))
            return;

        var modelPath = await _modelManager.GetModelPathAsync(algorithm, cancellationToken);
        var session = new InferenceSession(modelPath, _sessionOptions);
        
        _sessions.TryAdd(algorithm, session);
        _logger.LogInformation("Loaded model for algorithm {Algorithm}", algorithm);
    }

    public void UnloadModel(UpscaleAlgorithm algorithm)
    {
        if (_sessions.TryRemove(algorithm, out var session))
        {
            session?.Dispose();
            _logger.LogInformation("Unloaded model for algorithm {Algorithm}", algorithm);
        }
    }

    public IEnumerable<UpscaleAlgorithm> GetAvailableAlgorithms()
    {
        return Enum.GetValues<UpscaleAlgorithm>();
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            foreach (var session in _sessions.Values)
            {
                session?.Dispose();
            }
            _sessions.Clear();
            _sessionOptions?.Dispose();
            _disposed = true;
        }
    }
}
