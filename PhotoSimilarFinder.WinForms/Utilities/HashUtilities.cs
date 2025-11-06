using System;
using System.IO;
using System.Security.Cryptography;

namespace PhotoSimilarFinder.WinForms.Utilities;

public static class HashUtilities
{
    public static string ComputeSha256(string filePath)
    {
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(stream);
        return Convert.ToHexString(hash);
    }
}

