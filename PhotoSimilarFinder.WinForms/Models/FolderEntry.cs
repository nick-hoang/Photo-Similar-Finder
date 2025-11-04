namespace PhotoSimilarFinder.WinForms.Models;

public class FolderEntry
{
    public string Path { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public override string ToString() => Path;
}

