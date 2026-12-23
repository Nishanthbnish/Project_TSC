using System.Text;

namespace AgriTrade.Api.Documents;

public static class DocumentSecurityValidator
{
    public const long MaximumFileSizeBytes = 10 * 1024 * 1024;

    public static bool Validate(Stream content, string fileName, string mimeType, out string reason)
    {
        if (content.Length > MaximumFileSizeBytes)
        {
            reason = "The file exceeds the 10 MB upload limit.";
            return false;
        }

        if (content.Length == 0)
        {
            reason = "The file is empty.";
            return false;
        }

        if (content.Length < 8)
        {
            reason = "The file is too short to contain a supported document signature.";
            return false;
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension is not (".pdf" or ".jpg" or ".jpeg" or ".png"))
        {
            reason = "The file type is not allowed.";
            return false;
        }

        var originalPosition = content.Position;
        Span<byte> header = stackalloc byte[8];
        content.Position = 0;
        content.ReadExactly(header);
        content.Position = originalPosition;

        var isPdf = header[0..4].SequenceEqual("%PDF"u8);
        var isJpeg = header[0..3].SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF });
        var isPng = header.SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

        if (extension is ".pdf" && (!isPdf || mimeType != "application/pdf"))
        {
            reason = "PDF content or MIME type does not match.";
            return false;
        }
        if (extension is ".jpg" or ".jpeg" && (!isJpeg || mimeType is not ("image/jpeg")))
        {
            reason = "JPEG content or MIME type does not match.";
            return false;
        }
        if (extension is ".png" && (!isPng || mimeType != "image/png"))
        {
            reason = "PNG content or MIME type does not match.";
            return false;
        }

        reason = string.Empty;
        return true;
    }
}
