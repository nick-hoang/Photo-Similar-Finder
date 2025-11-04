using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PhotoSimilarFinder.WinForms.Models;

namespace PhotoSimilarFinder.WinForms.Services;

public interface ISimilaritySearchService
{
    IAsyncEnumerable<SimilarityResult> FindSimilarAsync(
        string queryImagePath,
        IEnumerable<string> sourceFolders,
        SimilaritySearchOptions options,
        IProgress<SearchProgress>? progress = null,
        CancellationToken cancellationToken = default);
}

