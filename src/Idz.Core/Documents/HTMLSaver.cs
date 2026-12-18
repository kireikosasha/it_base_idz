using System.Text;

namespace Idz.Core.Documents;

public sealed class HTMLSaver : DocumentSaver
{
    private const string Indent = "   ";

    public override string Format => "HTML";

    public override void Write(Stream stream, Document document)
    {
        using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        writer.Write(Render(document));
    }

    public static string Render(Document document)
    {
        var html = new StringBuilder()
            .AppendLine("<!DOCTYPE html>")
            .AppendLine("<html lang=\"uk\">")
            .AppendLine($"{Indent}<head>")
            .AppendLine($"{Indent}{Indent}<meta charset=\"UTF-8\">")
            .AppendLine($"{Indent}{Indent}<title>{Encode(document.Title)}</title>")
            .AppendLine($"{Indent}</head>")
            .AppendLine($"{Indent}<body>");
        foreach (var paragraph in document.Paragraphs)
        {
            html.AppendLine($"{Indent}{Indent}<p>")
                .AppendLine($"{Indent}{Indent}{Indent}{Encode(paragraph)}")
                .AppendLine($"{Indent}{Indent}</p>");
        }

        return html.AppendLine($"{Indent}</body>").AppendLine("</html>").ToString();
    }

    private static string Encode(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
