namespace Idz.App.Views;

internal interface ISingletonView : ITaskView
{
    event Action? ClassicRequested;
    event Action? LazyRequested;
    event Action? AcquireRequested;
    event Action? ReleaseRequested;
}
