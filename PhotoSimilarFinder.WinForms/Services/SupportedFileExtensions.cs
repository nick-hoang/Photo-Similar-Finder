using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PhotoSimilarFinder.WinForms.Services;

public static class SupportedFileExtensions
{
    public static readonly IReadOnlySet<string> ImageExtensions = new HashSet<string>(new[]
    {
        ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"
    }, StringComparer.OrdinalIgnoreCase);

    public static readonly IReadOnlySet<string> PdfExtensions = new HashSet<string>(new[]
    {
        ".pdf"
    }, StringComparer.OrdinalIgnoreCase);

    public static readonly IReadOnlySet<string> AllSupported = new HashSet<string>(
        ImageExtensions.Concat(PdfExtensions),
        StringComparer.OrdinalIgnoreCase);

    public static bool IsSupported(string filePath, bool enablePdfSupport = true)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath);
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }

        if (ImageExtensions.Contains(extension))
        {
            return true;
        }

        if (enablePdfSupport && PdfExtensions.Contains(extension))
        {
            return true;
        }

        return false;
    }

    public static bool IsImage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath);
        return !string.IsNullOrWhiteSpace(extension) && ImageExtensions.Contains(extension);
    }

    public static bool IsPdf(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath);
        return !string.IsNullOrWhiteSpace(extension) && PdfExtensions.Contains(extension);
    }
}

