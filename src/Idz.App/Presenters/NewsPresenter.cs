using System.Globalization;
using Idz.App.Views;
using Idz.Core;
using Idz.Core.News;

namespace Idz.App.Presenters;

internal sealed class NewsPresenter : Presenter<INewsView>
{
    private const int MaxCount = 100;
    private readonly INewsSource _source;

    public NewsPresenter(INewsSource source, Texts texts) : base(texts) => _source = source;

    public override void Attach(INewsView view) => view.NewsRequested += raw => Guarded(view, () => _ = LoadAsync(view, Count(raw)));

    private static int Count(string raw) =>
        int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var count) && count is >= 1 and <= MaxCount
            ? count
            : throw new InvalidInputException("newsCount", 1, MaxCount);

    private async Task LoadAsync(INewsView view, int count)
    {
        view.SetBusy(true);
        view.ShowResult(new[] { Texts["news.loading", count] });
        try
        {
            var download = await _source.LoadAsync(count);
            var news = NewsFormatter.ToLines(download.Items)
                .Prepend(string.Empty)
                .Prepend(Texts["news.header", download.Items.Count, DateTime.Now])
                .ToList();
            view.Lines = view.Lines.All(string.IsNullOrWhiteSpace) ? news : view.Lines.Append(string.Empty).Concat(news).ToList();
            view.ShowResult(download.Items
                .Select((item, index) => Texts["news.title", index + 1, item.Date, item.Title])
                .Prepend(Texts["news.loaded", download.Items.Count, download.Pages, download.Elapsed.TotalMilliseconds]));
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            view.ShowError(Texts["errors.network", e.Message]);
        }
        finally
        {
            view.SetBusy(false);
        }
    }
}
