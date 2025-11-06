using System;
using System.Numerics;

namespace PhotoSimilarFinder.WinForms.Features;

public sealed class ImageFeatureVector
{
    public ulong PerceptualHash { get; init; }

    public float[] Histogram { get; init; } = Array.Empty<float>();

    public int Width { get; init; }

    public int Height { get; init; }

    public Vector3 AverageColor { get; init; }

    public string Sha256Hash { get; init; } = string.Empty;

    public DateTime LastModifiedUtc { get; init; }
        = DateTime.MinValue;

    public long FileSizeBytes { get; init; }
        = 0;
}

