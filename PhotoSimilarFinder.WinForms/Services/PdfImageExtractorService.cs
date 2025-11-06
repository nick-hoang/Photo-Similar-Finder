using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace PhotoSimilarFinder.WinForms.Services;

public interface IPdfImageExtractor
{
    Task<Image?> ExtractFirstPageImageAsync(string pdfPath, CancellationToken cancellationToken = default);
}

public sealed class PdfImageExtractorService : IPdfImageExtractor
{
    public async Task<Image?> ExtractFirstPageImageAsync(string pdfPath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath))
        {
            return null;
        }

        return await Task.Run(() => ExtractFirstPageInternal(pdfPath, cancellationToken), cancellationToken).ConfigureAwait(false);
    }

    private static Image? ExtractFirstPageInternal(string pdfPath, CancellationToken cancellationToken)
    {
        try
        {
            // Extract embedded images from first page
            return TryExtractEmbeddedImage(pdfPath, cancellationToken);
        }
        catch
        {
            // Return null if extraction fails
            return null;
        }
    }

    private static Image? TryExtractEmbeddedImage(string pdfPath, CancellationToken cancellationToken)
    {

        using var document = PdfDocument.Open(pdfPath);
        if (document.NumberOfPages == 0)
        {
            return null;
        }

        var firstPage = document.GetPage(1);
        cancellationToken.ThrowIfCancellationRequested();

        // Look for images on the first page
        var images = firstPage.GetImages().ToList();
        if (images.Count == 0)
        {
            return null;
        }

        // Try each image until we find one that can be extracted
        foreach (var image in images)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                // Try to get the raw image bytes
                if (image.TryGetBytes(out var bytes) && bytes != null && bytes.Count > 0)
                {
                    // Convert IReadOnlyList<byte> to byte[]
                    var byteArray = bytes.ToArray();

                    // GDI+ requires the stream to remain open for the bitmap lifetime
                    // So we load the image and clone it to detach from the stream
                    using var stream = new MemoryStream(byteArray);
                    using var tempBitmap = new Bitmap(stream);
                    // Clone to create a new bitmap that doesn't depend on the stream
                    var bitmap = new Bitmap(tempBitmap);
                    // Return the first successfully extracted image
                    return bitmap;
                }
            }
            catch
            {
                // Try next image if this one fails
                continue;
            }
        }


        return null;
    }
}

