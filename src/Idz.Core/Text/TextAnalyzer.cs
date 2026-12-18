using Idz.Core.Files;

namespace Idz.Core.Text;

public sealed class TextAnalyzer : ITextAnalyzer
{
    public TextStatistics Analyze(TextDocument document)
    {
        var chars = document.Lines.SelectMany(line => line).ToArray();
        return new(
            document.SizeBytes,
            chars.Length,
            document.Lines.Sum(line => Words(line).Count()),
            document.Lines.Count(line => !string.IsNullOrWhiteSpace(line)),
            document.Lines.Count(string.IsNullOrWhiteSpace),
            chars.Count(Letters.IsVowel),
            chars.Count(Letters.IsConsonant),
            chars.Count(char.IsDigit),
            chars.Count(Letters.IsPunctuation),
            chars.Count(Letters.IsSpecial),
            chars.Count(Letters.IsCyrillic),
            chars.Count(Letters.IsLatin));
    }

    private static IEnumerable<string> Words(string line) =>
        line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Where(word => word.Any(char.IsLetterOrDigit));
}
