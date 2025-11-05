using System.Text.RegularExpressions;
using System.IO;

public static class FileNameHelper
{
    private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();
    private static readonly Regex MultipleUnderscoresRegex = new(@"_+", RegexOptions.Compiled);
    private static readonly Regex LeadingTrailingUnderscoreRegex = new(@"^_+|_+$", RegexOptions.Compiled);

    public static string SanitizeFileName(string fileName, int maxLength = 100)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return "file";

        var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        var cleaned = new string(
            nameWithoutExt
                .Where(ch => !InvalidFileNameChars.Contains(ch))
                .ToArray()
        );

        cleaned = Regex.Replace(cleaned, @"\s+|[^a-zA-Z0-9._-]", "_");

        cleaned = MultipleUnderscoresRegex.Replace(cleaned, "_");
        cleaned = LeadingTrailingUnderscoreRegex.Replace(cleaned, "");

        if (string.IsNullOrEmpty(cleaned))
            cleaned = "file";

        var result = cleaned;

        if (result.Length > maxLength)
        {
            var namePart = cleaned[..maxLength];
            result = namePart;
        }

        return result;
    }
}