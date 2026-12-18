using System.Text;
using HtmlAgilityPack;
using Idz.Core.Files;
using Idz.Core.Formats;

namespace Idz.Tests;

internal static class HtmlAssertions
{
    public static string Save(DocumentSaver saver, TextDocument document)
    {
        using var stream = new MemoryStream();
        saver.Write(stream, document);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    public static HtmlDocument Parse(string html)
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);
        return document;
    }

    public static string[] Paragraphs(HtmlDocument document) =>
        document.DocumentNode.Descendants("p").Select(p => HtmlEntity.DeEntitize(p.InnerText).Trim()).ToArray();
}
