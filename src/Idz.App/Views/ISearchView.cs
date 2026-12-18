namespace Idz.App.Views;

internal interface ISearchView : IDocumentView
{
    event Action<string>? FindRequested;
    event Action<string, string>? ReplaceRequested;
    event Action? FullNameRequested;
    event Action? EmailsRequested;
    event Action? PhonesRequested;
    event Action? FrequencyRequested;
}
