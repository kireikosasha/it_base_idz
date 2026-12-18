using Idz.Core.Files;
using Idz.Core.Formats;

namespace Idz.Tests;

internal static class PreparedDocuments
{
    public const string OneParagraph = "one_paragraph.txt";
    public const string SeveralParagraphs = "several_paragraphs.txt";
    public const string Empty = "empty.txt";

    public static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, "TestData", name);

    public static TextDocument Load(string name) => new TXTLoader().Load(PathOf(name));
}
