namespace Idz.Core.News;

public interface INewsSource
{
    Task<NewsDownload> LoadAsync(int count);
}
