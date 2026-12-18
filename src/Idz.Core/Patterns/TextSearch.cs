using System.Text.RegularExpressions;

namespace Idz.Core.Patterns;

public sealed class TextSearch : ITextSearch
{
    public Occurrence? First(Regex pattern, IReadOnlyList<string> lines) => Matches(pattern, lines).FirstOrDefault();

    public IReadOnlyList<Occurrence> All(Regex pattern, IReadOnlyList<string> lines) => Matches(pattern, lines).ToArray();

    public IReadOnlyList<WordCount> Frequency(IReadOnlyList<string> lines) => lines
        .SelectMany(line => Patterns.Word.Matches(line).Select(match => match.Value.ToLowerInvariant()))
        .GroupBy(word => word)
        .Select(group => new WordCount(group.Key, group.Count()))
        .OrderByDescending(item => item.Count)
        .ThenBy(item => item.Word, StringComparer.Ordinal)
        .ToArray();

    public Replacement Replace(Regex pattern, string replacement, IReadOnlyList<string> lines) => new(
        lines.Select(line => pattern.Replace(line, replacement.Replace("$", "$$", StringComparison.Ordinal))).ToArray(),
        lines.Sum(line => pattern.Matches(line).Count));

    private static IEnumerable<Occurrence> Matches(Regex pattern, IReadOnlyList<string> lines) =>
        lines.SelectMany((line, index) => pattern.Matches(line).Select(match => new Occurrence(match.Value, index + 1, match.Index + 1)));
}
