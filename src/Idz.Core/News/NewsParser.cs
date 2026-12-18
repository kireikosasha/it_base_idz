using System.Net;
using System.Text.RegularExpressions;

namespace Idz.Core.News;

public static class NewsParser
{
    public static readonly Regex Item = new(
        @"<div class=""a-container"">\s*<h4><a href=""(?<link>[^""]*)""[^>]*>(?<title>.*?)</a></h4>\s*"
        + @"<div class=""text"">(?<annotation>.*?)</div>.*?<div class=""date-container"">(?<date>[^<]*)</div>",
        RegexOptions.Singleline);

    private static readonly Regex Block = new(@"</?(?:p|div|br|li|h\d)\b[^>]*>", RegexOptions.IgnoreCase);
    private static readonly Regex Tag = new("<[^>]+>");
    private static readonly Regex Spaces = new(@"\s+");

    public static IEnumerable<NewsItem> Parse(string html) => Item.Matches(html).Select(match => new NewsItem(
        Clean(match.Groups["title"].Value),
        Clean(match.Groups["annotation"].Value),
        Clean(match.Groups["date"].Value),
        Link(match.Groups["link"].Value)));

    private static string Clean(string html) =>
        Spaces.Replace(WebUtility.HtmlDecode(Tag.Replace(Block.Replace(html, " "), string.Empty)), " ").Trim();

    private static string Link(string href) =>
        WebUtility.HtmlDecode(href.StartsWith("//", StringComparison.Ordinal) ? "https:" + href : href);
}
