using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace Idz.Core.Formats;

public sealed class HTMLLoader : DocumentLoader
{
    private static readonly HashSet<string> Ignored = new(StringComparer.OrdinalIgnoreCase)
    {
        "head", "title", "meta", "link", "script", "style", "template", "noscript",
    };

    private static readonly HashSet<string> Blocks = new(StringComparer.OrdinalIgnoreCase)
    {
        "p", "div", "h1", "h2", "h3", "h4", "h5", "h6", "li", "tr", "blockquote", "pre", "section", "article",
    };

    private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled);

    public override IReadOnlyList<string> Read(Stream stream)
    {
        var html = new HtmlDocument();
        html.Load(stream, Encoding.UTF8);
        var paragraphs = new List<string>();
        var current = new StringBuilder();
        Walk(html.DocumentNode.SelectSingleNode("//body") ?? html.DocumentNode, paragraphs, current);
        Flush(paragraphs, current);
        return paragraphs;
    }

    private static void Walk(HtmlNode node, List<string> paragraphs, StringBuilder current)
    {
        foreach (var child in node.ChildNodes)
        {
            if (child.NodeType == HtmlNodeType.Text)
            {
                current.Append(HtmlEntity.DeEntitize(child.InnerText));
            }
            else if (child.NodeType != HtmlNodeType.Element || Ignored.Contains(child.Name))
            {
                continue;
            }
            else if (child.Name == "br")
            {
                Flush(paragraphs, current);
            }
            else if (Blocks.Contains(child.Name))
            {
                Flush(paragraphs, current);
                Walk(child, paragraphs, current);
                Flush(paragraphs, current);
            }
            else
            {
                Walk(child, paragraphs, current);
            }
        }
    }

    private static void Flush(List<string> paragraphs, StringBuilder current)
    {
        var text = Spaces.Replace(current.ToString(), " ").Trim();
        if (text.Length > 0)
        {
            paragraphs.Add(text);
        }

        current.Clear();
    }
}
