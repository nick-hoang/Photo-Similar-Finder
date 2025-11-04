namespace PhotoSimilarFinder.WinForms.Models;

public class SimilaritySearchOptions
{
    public int MaxResults { get; init; } = 50;

    public double? MinimumScore { get; init; }
        = null;

    /// <summary>
    /// Maximum degree of parallelism for similarity scoring (0 = auto).
    /// </summary>
    public int MaxDegreeOfParallelism { get; init; } = 0;
}

