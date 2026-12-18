namespace Idz.Core.Observers;

public sealed class EditedDocument : IDocumentSubject
{
    private readonly List<IDocumentObserver> _observers = new();

    public string Text { get; private set; } = string.Empty;

    public string PreviousText { get; private set; } = string.Empty;

    public string? FilePath { get; private set; }

    public IReadOnlyList<string> Lines => Text.Replace("\r\n", "\n").Split('\n');

    public void Attach(IDocumentObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Detach(IDocumentObserver observer) => _observers.Remove(observer);

    public void Notify()
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.Update(this);
        }
    }

    public void Change(string before, string after, string? filePath)
    {
        (PreviousText, Text, FilePath) = (before, after, filePath);
        Notify();
    }
}
