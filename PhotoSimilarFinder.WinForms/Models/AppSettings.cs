using System.Collections.Generic;
using System.Linq;

namespace PhotoSimilarFinder.WinForms.Models;

public class AppSettings
{
    public List<FolderEntry> SourceFolders { get; set; } = new();

    /// <summary>
    /// Maximum number of results to return from a similarity search.
    /// </summary>
    public int MaxResults { get; set; } = 50;

    /// <summary>
    /// Maximum number of worker threads for similarity scoring (0 = auto).
    /// </summary>
    public int MaxParallelism { get; set; } = 0;

    public static AppSettings CreateDefault() => new();

    public IEnumerable<string> GetEnabledFolders()
        => SourceFolders.Where(folder => folder.IsEnabled).Select(folder => folder.Path);
}

