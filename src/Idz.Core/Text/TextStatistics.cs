namespace Idz.Core.Text;

public sealed record TextStatistics(
    long SizeBytes, int Characters, int Words, int Paragraphs, int EmptyLines,
    int Vowels, int Consonants, int Digits, int Punctuation, int Specials, int Cyrillic, int Latin)
{
    public const int AuthorPage = 1800;

    public double SizeKilobytes => SizeBytes / 1024.0;

    public double AuthorPages => (double)Characters / AuthorPage;
}
