namespace Idz.App.Views;

internal interface IEditorView : IDocumentView
{
    string? FilePath { get; set; }

    event Action? NewRequested;
    event Action<string>? OpenRequested;
    event Action<string>? SaveRequested;
    event Action? StatisticsRequested;
    event Action? CleanRequested;
}
