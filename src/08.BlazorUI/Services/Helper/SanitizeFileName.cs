using System.Text.RegularExpressions;
using System.IO;
using System.Linq; 

namespace MyApp.BlazorUI.Services.Helper;
public static partial class FileNameHelper
{
    private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

    [GeneratedRegex(@"_+")]
    private static partial Regex MultipleUnderscoresRegex();

    [GeneratedRegex(@"^_+|_+$")]
    private static partial Regex LeadingTrailingUnderscoreRegex();
    
    [GeneratedRegex(@"\s+|[^a-zA-Z0-9._-]", RegexOptions.Compiled)]
    private static partial Regex WhitespaceAndInvalidCharReplacer();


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
        
        cleaned = WhitespaceAndInvalidCharReplacer().Replace(cleaned, "_");

        cleaned = MultipleUnderscoresRegex().Replace(cleaned, "_");

        cleaned = LeadingTrailingUnderscoreRegex().Replace(cleaned, "");

        if (string.IsNullOrEmpty(cleaned))
            cleaned = "file";

        var result = cleaned;

        if (result.Length > maxLength)
        {
            result = cleaned[..maxLength];
        }

        return result;
    }
}