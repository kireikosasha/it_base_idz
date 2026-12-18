using Idz.App.Views;
using Idz.Core;

namespace Idz.App.Presenters;

internal abstract class Presenter<TView>
    where TView : ITaskView
{
    protected Presenter(Texts texts) => Texts = texts;

    protected Texts Texts { get; }

    public abstract void Attach(TView view);

    protected void Guarded(TView view, Action action)
    {
        try
        {
            action();
        }
        catch (InvalidInputException e)
        {
            view.ShowError(Texts[$"errors.{e.Key}", e.Args]);
        }
    }
}
