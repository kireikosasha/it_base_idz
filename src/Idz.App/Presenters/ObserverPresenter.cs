using Idz.App.Views;
using Idz.Core.Observers;

namespace Idz.App.Presenters;

internal sealed class ObserverPresenter : Presenter<IObserverView>, INotificationSink
{
    private const int Shown = 12;
    private readonly EditedDocument _document = new();
    private readonly List<string> _messages = new();
    private IObserverView? _view;

    public ObserverPresenter(Texts texts) : base(texts)
    {
        _document.Attach(new SurnameObserver(this));
        _document.Attach(new AutoSaveObserver(this));
    }

    public override void Attach(IObserverView view)
    {
        _view = view;
        view.TextEdited += (before, after) => _document.Change(before, after, view.FilePath);
    }

    public void Publish(Notification notification)
    {
        _messages.Add($"{notification.Time:HH:mm:ss}  {Texts["observers." + notification.Key, notification.Args]}");
        _view?.ShowResult(_messages.TakeLast(Shown).Prepend(Texts["observers.header"]));
    }
}
