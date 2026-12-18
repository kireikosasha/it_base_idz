namespace Idz.App.Views;

internal interface ITaskView
{
    void ShowResult(IEnumerable<string> lines);

    void ShowError(string message);
}
