using System.Diagnostics;
using System.Globalization;

namespace Idz.Core.News;

public sealed class ZnuNewsClient : INewsSource
{
    public const int PageSize = 10;
    private const string Url = "https://www.znu.edu.ua/cms/index.php?action=news/view&start={0}&site_id=27&lang=ukr";
    private readonly HttpClient _http;

    public ZnuNewsClient(HttpClient http) => _http = http;

    public async Task<NewsDownload> LoadAsync(int count)
    {
        var watch = Stopwatch.StartNew();
        var items = new List<NewsItem>();
        var pages = 0;
        while (items.Count < count)
        {
            var html = await _http.GetStringAsync(new Uri(string.Format(CultureInfo.InvariantCulture, Url, pages * PageSize)))
                .ConfigureAwait(false);
            pages++;
            var page = NewsParser.Parse(html).ToList();
            if (page.Count == 0)
            {
                break;
            }

            items.AddRange(page.Take(count - items.Count));
        }

        return new NewsDownload(items, pages, watch.Elapsed);
    }
}
