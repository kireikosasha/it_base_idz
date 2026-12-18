using Idz.Core.Documents;
using Idz.Core.Files;

namespace Idz.Tests;

internal static class PreparedDocuments
{
    public const string OneParagraph = "one_paragraph.txt";
    public const string SeveralParagraphs = "several_paragraphs.txt";
    public const string Empty = "empty.txt";

    public static HTMLDocument Load(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", name);
        var text = new TextFileReader().Read(path);
        return new HTMLDocument(Path.GetFileNameWithoutExtension(name), text.Lines);
    }
}
