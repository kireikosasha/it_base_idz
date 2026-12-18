using System.Text.RegularExpressions;

namespace Idz.Core.Patterns;

public static class Patterns
{
    public static readonly Regex FullName = new(@"\b\p{Lu}\p{Ll}+ \p{Lu}\p{Ll}+\b");
    public static readonly Regex Email = new(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,}\b");
    public static readonly Regex MobilePhone = new(@"(?<!\d)(?:\+?38[\s-]?)?\(?0(?:39|50|6[3678]|7[357]|9[1-9])\)?[\s-]?\d{3}[\s-]?\d{2}[\s-]?\d{2}(?!\d)");
    public static readonly Regex Word = new(@"\p{L}+(?:['’]\p{L}+)*");

    public static Regex Literal(string sequence) =>
        sequence.Length > 0 ? new(Regex.Escape(sequence)) : throw new InvalidInputException("emptySequence");
}
