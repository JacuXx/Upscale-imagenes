using OpenCvSharp;
using ImageUpscaler.Core.Interfaces;
using ImageUpscaler.Core.Models;
using Microsoft.Extensions.Logging;

namespace ImageUpscaler.Core.Services;

public class OpenCvImageProcessor : IImageProcessor
{
    private readonly ILogger<OpenCvImageProcessor> _logger;

    public OpenCvImageProcessor(ILogger<OpenCvImageProcessor> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public byte[] PreprocessImage(byte[] imageData, UpscaleOptions options)
    {
        try
        {
            using var mat = Mat.ImDecode(imageData, ImreadModes.Color);
            if (mat.Empty())
                throw new ArgumentException("Failed to decode image for preprocessing");

            using var processedMat = new Mat();
            mat.CopyTo(processedMat);

            // Aplicar filtros de preprocesamiento según las opciones
            ApplyDenoising(processedMat);
            ApplySharpening(processedMat);
            NormalizeColors(processedMat);

            return processedMat.ImEncode(".png");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during image preprocessing");
            return imageData; // Devolver imagen original si falla el preprocesamiento
        }
    }

    public byte[] PostprocessImage(byte[] imageData, UpscaleOptions options)
    {
        try
        {
            using var mat = Mat.ImDecode(imageData, ImreadModes.Color);
            if (mat.Empty())
                throw new ArgumentException("Failed to decode image for postprocessing");

            using var processedMat = new Mat();
            mat.CopyTo(processedMat);

            // Aplicar filtros de postprocesamiento
            ApplyColorCorrection(processedMat);
            ApplyFinalSharpening(processedMat);
            ReduceArtifacts(processedMat);

            return processedMat.ImEncode(".png");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during image postprocessing");
            return imageData; // Devolver imagen original si falla el postprocesamiento
        }
    }

    public (int width, int height) GetImageDimensions(byte[] imageData)
    {
        using var mat = Mat.ImDecode(imageData, ImreadModes.Unchanged);
        if (mat.Empty())
            throw new ArgumentException("Failed to decode image to get dimensions");

        return (mat.Width, mat.Height);
    }

    public bool IsValidImageFormat(byte[] imageData)
    {
        if (imageData == null || imageData.Length < 8)
            return false;

        try
        {
            using var mat = Mat.ImDecode(imageData, ImreadModes.Unchanged);
            return !mat.Empty();
        }
        catch
        {
            return false;
        }
    }

    public byte[] ConvertImageFormat(byte[] imageData, ImageFormat targetFormat, int quality = 95)
    {
        using var mat = Mat.ImDecode(imageData, ImreadModes.Color);
        if (mat.Empty())
            throw new ArgumentException("Failed to decode image for format conversion");

        var extension = GetFileExtension(targetFormat);
        var encodeParams = GetEncodeParameters(targetFormat, quality);

        return mat.ImEncode(extension, encodeParams);
    }

    private void ApplyDenoising(Mat mat)
    {
        // Aplicar filtro de reducción de ruido suave
        using var denoised = new Mat();
        Cv2.BilateralFilter(mat, denoised, 5, 50, 50);
        denoised.CopyTo(mat);
    }

    private void ApplySharpening(Mat mat)
    {
        // Aplicar filtro de nitidez suave
        using var blurred = new Mat();
        using var sharpened = new Mat();
        
        Cv2.GaussianBlur(mat, blurred, new Size(3, 3), 0);
        Cv2.AddWeighted(mat, 1.5, blurred, -0.5, 0, sharpened);
        sharpened.CopyTo(mat);
    }

    private void NormalizeColors(Mat mat)
    {
        // Normalizar el contraste y brillo
        using var lab = new Mat();
        Cv2.CvtColor(mat, lab, ColorConversionCodes.BGR2Lab);
        
        var channels = Cv2.Split(lab);
        try
        {
            // Aplicar CLAHE solo al canal L (luminancia)
            using var clahe = Cv2.CreateCLAHE(2.0, new Size(8, 8));
            clahe.Apply(channels[0], channels[0]);
            
            Cv2.Merge(channels, lab);
            Cv2.CvtColor(lab, mat, ColorConversionCodes.Lab2BGR);
        }
        finally
        {
            foreach (var channel in channels)
                channel?.Dispose();
        }
    }

    private void ApplyColorCorrection(Mat mat)
    {
        // Corrección básica de color
        using var yuv = new Mat();
        Cv2.CvtColor(mat, yuv, ColorConversionCodes.BGR2YUV);
        
        var channels = Cv2.Split(yuv);
        try
        {
            // Ajustar saturación (canal U y V)
            Cv2.ConvertScaleAbs(channels[1], channels[1], 1.1, 0); // U
            Cv2.ConvertScaleAbs(channels[2], channels[2], 1.1, 0); // V
            
            Cv2.Merge(channels, yuv);
            Cv2.CvtColor(yuv, mat, ColorConversionCodes.YUV2BGR);
        }
        finally
        {
            foreach (var channel in channels)
                channel?.Dispose();
        }
    }

    private void ApplyFinalSharpening(Mat mat)
    {
        // Aplicar filtro unsharp mask para nitidez final
        using var blurred = new Mat();
        using var mask = new Mat();
        using var sharpened = new Mat();
        
        Cv2.GaussianBlur(mat, blurred, new Size(5, 5), 1.0);
        Cv2.Subtract(mat, blurred, mask);
        Cv2.AddWeighted(mat, 1.0, mask, 0.3, 0, sharpened);
        sharpened.CopyTo(mat);
    }

    private void ReduceArtifacts(Mat mat)
    {
        // Reducir artefactos usando filtro mediano suave
        using var filtered = new Mat();
        Cv2.MedianBlur(mat, filtered, 3);
        
        // Combinar con la imagen original para mantener detalles
        Cv2.AddWeighted(mat, 0.85, filtered, 0.15, 0, mat);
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

    private int[] GetEncodeParameters(ImageFormat format, int quality)
    {
        return format switch
        {
            ImageFormat.JPEG => new[] { (int)ImwriteFlags.JpegQuality, quality },
            ImageFormat.PNG => new[] { (int)ImwriteFlags.PngCompression, 9 },
            ImageFormat.WEBP => new[] { 64, quality }, // WEBP_QUALITY parameter
            _ => Array.Empty<int>()
        };
    }
}
