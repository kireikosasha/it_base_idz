namespace Idz.App.Views;

internal interface IObserverView : ITaskView
{
    string? FilePath { get; }

    event Action<string, string>? TextEdited;
}
