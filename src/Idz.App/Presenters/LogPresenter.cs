using System.Runtime.CompilerServices;
using Idz.App.Views;
using Idz.Core;
using Idz.Core.Logging;

namespace Idz.App.Presenters;

internal sealed class LogPresenter : Presenter<ILogView>
{
    private readonly EditorLog _log = EditorLog.Instance;

    public LogPresenter(Texts texts) : base(texts)
    {
    }

    public override void Attach(ILogView view)
    {
        view.TextEdited += (before, after) => _log.Record(before, after);
        view.ShowLogRequested += () => view.ShowResult(Show());
        view.ClearLogRequested += () => Clear(view);
        view.SaveLogRequested += path => Guarded(view, () => Save(view, path));
    }

    private IEnumerable<string> Show()
    {
        var entries = EditorLog.Instance.Entries;
        yield return Texts["log.singleton", RuntimeHelpers.GetHashCode(_log), ReferenceEquals(_log, EditorLog.Instance)];
        yield return Texts["log.count", entries.Count];
        foreach (var entry in entries)
        {
            yield return entry.ToString();
        }
    }

    private void Clear(ILogView view)
    {
        _log.Clear();
        view.ShowResult(new[] { Texts["log.cleared"] });
    }

    private void Save(ILogView view, string path)
    {
        try
        {
            EditorLog.Instance.SaveTo(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidInputException("unwritable", Path.GetFileName(path));
        }

        view.ShowResult(new[] { Texts["log.saved", path, _log.Entries.Count] });
    }
}
