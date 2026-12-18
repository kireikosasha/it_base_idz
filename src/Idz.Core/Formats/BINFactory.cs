namespace Idz.Core.Formats;

public sealed class BINFactory : IDocumentFactory
{
    public DocumentLoader CreateLoader() => new BINLoader();

    public DocumentSaver CreateSaver() => new BINSaver();
}
