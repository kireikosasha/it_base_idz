using Idz.App.Presenters;
using Idz.App.Views;
using Idz.Core.Files;
using Idz.Core.News;
using Idz.Core.Patterns;
using Idz.Core.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Idz.App;

internal static class Bootstrap
{
    public static ServiceProvider Build() => new ServiceCollection()
        .AddSingleton(Texts.Load())
        .AddSingleton(CreateHttpClient())
        .AddSingleton<ITextFileReader, TextFileReader>()
        .AddSingleton<ITextAnalyzer, TextAnalyzer>()
        .AddSingleton<IWhitespaceCleaner, WhitespaceCleaner>()
        .AddSingleton<ITextSearch, TextSearch>()
        .AddSingleton<INewsSource, ZnuNewsClient>()
        .AddSingleton<EditorPresenter>()
        .AddSingleton<SearchPresenter>()
        .AddSingleton<NewsPresenter>()
        .AddSingleton<LogPresenter>()
        .AddSingleton<SingletonPresenter>()
        .AddSingleton<MainForm>()
        .BuildServiceProvider();

    private static HttpClient CreateHttpClient()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) Idz.App/1.0");
        return http;
    }
}
