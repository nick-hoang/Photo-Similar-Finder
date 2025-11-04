using System;
using System.Drawing;

namespace PhotoSimilarFinder.WinForms.Models;

public class SimilarityResult
{
    public string FilePath { get; init; } = string.Empty;

    public double Score { get; init; }
        = double.NaN;

    public Size Dimensions { get; init; }
        = Size.Empty;

    public long FileSizeBytes { get; init; }
        = 0;

    public DateTime LastModifiedUtc { get; init; }
        = DateTime.MinValue;
}

