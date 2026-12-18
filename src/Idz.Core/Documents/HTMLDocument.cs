namespace Idz.Core.Documents;

public sealed class HTMLDocument : Document
{
    public HTMLDocument(string title, IReadOnlyList<string> lines) : base(title, lines)
    {
    }

    protected override DocumentSaver CreateSaver() => new HTMLSaver();
}
