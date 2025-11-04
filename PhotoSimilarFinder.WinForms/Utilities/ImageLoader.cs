using System;
using System.Drawing;
using System.IO;

namespace PhotoSimilarFinder.WinForms.Utilities;

public static class ImageLoader
{
    public static Image? LoadImage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }

        try
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
            return (Image)image.Clone();
        }
        catch
        {
            return null;
        }
    }
}

