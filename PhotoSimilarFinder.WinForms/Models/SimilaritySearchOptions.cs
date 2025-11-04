namespace PhotoSimilarFinder.WinForms.Models;

public class SimilaritySearchOptions
{
    public int MaxResults { get; init; } = 50;

    public double? MinimumScore { get; init; }
        = null;
}

