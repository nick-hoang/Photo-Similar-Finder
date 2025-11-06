using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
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
                byte[]? imageBytes = null;

                // Method 1: TryGetBytes (for decoded images) - primary method
                if (image.TryGetBytes(out var decodedBytes) && decodedBytes != null && decodedBytes.Count > 0)
                {
                    imageBytes = decodedBytes.ToArray();
                }
                // Method 2: Try RawBytes property via reflection (for raw embedded images)
                else
                {
                    try
                    {
                        // Use reflection to access RawBytes property if it exists
                        var imageType = image.GetType();
                        var rawBytesProperty = imageType.GetProperty("RawBytes", BindingFlags.Public | BindingFlags.Instance);
                        if (rawBytesProperty != null)
                        {
                            var rawBytes = rawBytesProperty.GetValue(image);
                            if (rawBytes is IReadOnlyList<byte> rawBytesList && rawBytesList.Count > 0)
                            {
                                imageBytes = rawBytesList.ToArray();
                            }
                        }
                    }
                    catch
                    {
                        // RawBytes might not be available or accessible
                    }
                }

                // Method 3: Try to access image data through the underlying dictionary/stream
                if (imageBytes == null || imageBytes.Length == 0)
                {
                    try
                    {
                        // Try to get the image data through the image's underlying structure
                        var imageType = image.GetType();
                        
                        // Try to get ImageDictionary or similar property
                        var dictProperty = imageType.GetProperty("ImageDictionary", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        if (dictProperty == null)
                        {
                            dictProperty = imageType.GetProperty("Dictionary", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                        }
                        
                        if (dictProperty != null)
                        {
                            var dict = dictProperty.GetValue(image);
                            if (dict != null)
                            {
                                // Try to get Stream property from dictionary
                                var streamProperty = dict.GetType().GetProperty("Stream", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                if (streamProperty != null)
                                {
                                    var streamObj = streamProperty.GetValue(dict);
                                    if (streamObj != null)
                                    {
                                        // Try to get Data or Bytes property from stream
                                        var dataProperty = streamObj.GetType().GetProperty("Data", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                        if (dataProperty == null)
                                        {
                                            dataProperty = streamObj.GetType().GetProperty("Bytes", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                                        }
                                        
                                        if (dataProperty != null)
                                        {
                                            var data = dataProperty.GetValue(streamObj);
                                            if (data is byte[] dataArray && dataArray.Length > 0)
                                            {
                                                imageBytes = dataArray;
                                            }
                                            else if (data is IReadOnlyList<byte> dataList && dataList.Count > 0)
                                            {
                                                imageBytes = dataList.ToArray();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        // This method might not work for all PDF structures
                    }
                }

                if (imageBytes != null && imageBytes.Length > 0)
                {
                    // Try to create bitmap from the image bytes
                    try
                    {
                        using var stream = new MemoryStream(imageBytes);
                        using var tempBitmap = new Bitmap(stream);
                        // Clone to create a new bitmap that doesn't depend on the stream
                        var bitmap = new Bitmap(tempBitmap);
                        // Return the first successfully extracted image
                        return bitmap;
                    }
                    catch
                    {
                        // Image bytes might not be in a format GDI+ can read directly
                        // Try next image
                        continue;
                    }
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

