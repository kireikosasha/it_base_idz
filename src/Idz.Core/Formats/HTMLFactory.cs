namespace Idz.Core.Formats;

public sealed class HTMLFactory : IDocumentFactory
{
    public DocumentLoader CreateLoader() => new HTMLLoader();

    public DocumentSaver CreateSaver() => new HTMLSaver();
}
