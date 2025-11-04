using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Features;

namespace PhotoSimilarFinder.WinForms.Services;

public sealed class ImageFeatureExtractor
{
    private const int HistogramBinsPerChannel = 4;
    private const int HistogramLength = HistogramBinsPerChannel * HistogramBinsPerChannel * HistogramBinsPerChannel;

    public async Task<ImageFeatureVector?> ExtractAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }

        return await Task.Run(() => ExtractInternal(filePath, cancellationToken), cancellationToken).ConfigureAwait(false);
    }

    private static ImageFeatureVector? ExtractInternal(string filePath, CancellationToken cancellationToken)
    {
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var bitmap = new Bitmap(stream);

        cancellationToken.ThrowIfCancellationRequested();

        var hash = ComputePerceptualHash(bitmap);
        var histogram = new float[HistogramLength];
        var averageColor = ComputeHistogramAndAverage(bitmap, histogram);

        var info = new FileInfo(filePath);
        return new ImageFeatureVector
        {
            PerceptualHash = hash,
            Histogram = histogram,
            Width = bitmap.Width,
            Height = bitmap.Height,
            AverageColor = averageColor,
            LastModifiedUtc = info.LastWriteTimeUtc,
            FileSizeBytes = info.Length
        };
    }

    private static ulong ComputePerceptualHash(Bitmap bitmap)
    {
        const int size = 32;
        using var resized = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(resized))
        {
            graphics.DrawImage(bitmap, new Rectangle(0, 0, size, size));
        }

        double total = 0;
        var gray = new double[size, size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var pixel = resized.GetPixel(x, y);
                var value = pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114;
                gray[x, y] = value;
                total += value;
            }
        }

        var avg = total / (size * size);
        ulong hash = 0;
        var bitIndex = 0;
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (gray[x, y] >= avg)
                {
                    hash |= 1UL << bitIndex;
                }
                bitIndex++;
                if (bitIndex == 64)
                {
                    return hash;
                }
            }
        }

        return hash;
    }

    private static Vector3 ComputeHistogramAndAverage(Bitmap bitmap, float[] histogram)
    {
        var width = bitmap.Width;
        var height = bitmap.Height;
        if (width == 0 || height == 0)
        {
            return Vector3.Zero;
        }

        long totalR = 0;
        long totalG = 0;
        long totalB = 0;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                var rBin = pixel.R * HistogramBinsPerChannel / 256;
                var gBin = pixel.G * HistogramBinsPerChannel / 256;
                var bBin = pixel.B * HistogramBinsPerChannel / 256;
                var index = rBin * HistogramBinsPerChannel * HistogramBinsPerChannel + gBin * HistogramBinsPerChannel + bBin;
                histogram[index]++;

                totalR += pixel.R;
                totalG += pixel.G;
                totalB += pixel.B;
            }
        }

        var totalPixels = width * height;
        for (var i = 0; i < histogram.Length; i++)
        {
            histogram[i] /= totalPixels;
        }

        if (totalPixels == 0)
        {
            return Vector3.Zero;
        }

        var factor = 1f / totalPixels;
        return new Vector3((float)(totalR * factor / 255.0), (float)(totalG * factor / 255.0), (float)(totalB * factor / 255.0));
    }
}

