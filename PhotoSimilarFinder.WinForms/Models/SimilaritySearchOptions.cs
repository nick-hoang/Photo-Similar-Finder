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

    public bool EnablePrefilter { get; init; } = true;

    public int HashFilterTolerance { get; init; } = 12;

    public double ColorFilterTolerance { get; init; } = 0.25;
}

