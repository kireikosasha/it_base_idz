namespace Idz.Core.Documents;

public sealed class BINDocument : Document
{
    public BINDocument(string title, IReadOnlyList<string> lines) : base(title, lines)
    {
    }

    protected override DocumentSaver CreateSaver() => new BINSaver();
}
