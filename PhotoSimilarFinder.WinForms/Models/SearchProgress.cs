namespace PhotoSimilarFinder.WinForms.Models;

public readonly record struct SearchProgress(int ProcessedCount, int TotalCount)
{
    public double? Percentage => TotalCount == 0
        ? null
        : (double)ProcessedCount / TotalCount;
}

