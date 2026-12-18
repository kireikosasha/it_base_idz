namespace Idz.App.Views;

internal interface INewsView : IDocumentView
{
    event Action<string>? NewsRequested;

    void SetBusy(bool busy);
}
