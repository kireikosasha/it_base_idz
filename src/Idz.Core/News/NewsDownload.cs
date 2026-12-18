namespace Idz.Core.News;

public sealed record NewsDownload(IReadOnlyList<NewsItem> Items, int Pages, TimeSpan Elapsed);
