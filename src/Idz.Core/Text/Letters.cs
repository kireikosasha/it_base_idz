namespace Idz.Core.Text;

public static class Letters
{
    public const string Vowels = "аеєиіїоуюяыэёaeiou";
    public const string Signs = "ьъ";
    public const string Punctuation = ".,;:!?…-–—'\"«»()[]{}";

    public static bool IsCyrillic(char c) => char.IsLetter(c) && c is >= '\u0400' and <= '\u04FF';

    public static bool IsLatin(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z';

    public static bool IsVowel(char c) => Vowels.Contains(char.ToLowerInvariant(c));

    public static bool IsConsonant(char c) => (IsCyrillic(c) || IsLatin(c)) && !IsVowel(c) && !Signs.Contains(char.ToLowerInvariant(c));

    public static bool IsPunctuation(char c) => Punctuation.Contains(c);

    public static bool IsSpecial(char c) => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c) && !IsPunctuation(c);
}
