namespace Idz.Core.Documents;

public sealed class TXTDocument : Document
{
    public TXTDocument(string title, IReadOnlyList<string> lines) : base(title, lines)
    {
    }

    protected override DocumentSaver CreateSaver() => new TXTSaver();
}
