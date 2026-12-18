using System.Text;

namespace Idz.Core.News;

public static class NewsFormatter
{
    private const int Width = 110;
    private const string Indent = "   ";

    public static IEnumerable<string> ToLines(IEnumerable<NewsItem> items) => items.SelectMany((item, index) =>
        new[] { $"{index + 1}. {item.Title}", $"{Indent}{item.Date}" }
            .Concat(Wrap(item.Annotation).Select(line => Indent + line))
            .Append(Indent + item.Link)
            .Append(string.Empty));

    private static IEnumerable<string> Wrap(string text)
    {
        var line = new StringBuilder();
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > Width)
            {
                yield return line.ToString();
                line.Clear();
            }

            line.Append(line.Length > 0 ? " " : string.Empty).Append(word);
        }

        if (line.Length > 0)
        {
            yield return line.ToString();
        }
    }
}
