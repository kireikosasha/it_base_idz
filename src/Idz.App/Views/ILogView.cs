namespace Idz.App.Views;

internal interface ILogView : ITaskView
{
    event Action<string, string>? TextEdited;
    event Action? ShowLogRequested;
    event Action? ClearLogRequested;
    event Action<string>? SaveLogRequested;
}
