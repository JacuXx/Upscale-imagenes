using ImageUpscaler.Core.Models;

namespace ImageUpscaler.Core.Interfaces;

public interface IImageUpscaler
{
    Task<UpscaleResult> UpscaleImageAsync(
        string inputPath, 
        string outputPath, 
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default);

    Task<UpscaleResult> UpscaleImageAsync(
        byte[] imageData,
        string outputPath,
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default);

    Task<byte[]> UpscaleImageToMemoryAsync(
        byte[] imageData,
        UpscaleOptions options,
        IProgress<ProcessingProgress>? progress = null,
        CancellationToken cancellationToken = default);

    bool IsModelAvailable(UpscaleAlgorithm algorithm);
    Task LoadModelAsync(UpscaleAlgorithm algorithm, CancellationToken cancellationToken = default);
    void UnloadModel(UpscaleAlgorithm algorithm);
    IEnumerable<UpscaleAlgorithm> GetAvailableAlgorithms();
}

public interface IImageProcessor
{
    byte[] PreprocessImage(byte[] imageData, UpscaleOptions options);
    byte[] PostprocessImage(byte[] imageData, UpscaleOptions options);
    (int width, int height) GetImageDimensions(byte[] imageData);
    bool IsValidImageFormat(byte[] imageData);
    byte[] ConvertImageFormat(byte[] imageData, ImageFormat targetFormat, int quality = 95);
}

public interface IModelManager
{
    Task<string> GetModelPathAsync(UpscaleAlgorithm algorithm, CancellationToken cancellationToken = default);
    Task<bool> IsModelDownloadedAsync(UpscaleAlgorithm algorithm);
    Task DownloadModelAsync(UpscaleAlgorithm algorithm, IProgress<double>? progress = null, CancellationToken cancellationToken = default);
    string GetModelDirectory();
    long GetModelSize(UpscaleAlgorithm algorithm);
}
