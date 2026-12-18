using System.Text.RegularExpressions;

namespace Idz.Core.Patterns;

public interface ITextSearch
{
    Occurrence? First(Regex pattern, IReadOnlyList<string> lines);

    IReadOnlyList<Occurrence> All(Regex pattern, IReadOnlyList<string> lines);

    IReadOnlyList<WordCount> Frequency(IReadOnlyList<string> lines);

    Replacement Replace(Regex pattern, string replacement, IReadOnlyList<string> lines);
}
