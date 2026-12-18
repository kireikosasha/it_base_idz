namespace Idz.Core.Observers;

public interface IDocumentSubject
{
    void Attach(IDocumentObserver observer);

    void Detach(IDocumentObserver observer);

    void Notify();
}
