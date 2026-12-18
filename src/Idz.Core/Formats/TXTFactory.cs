namespace Idz.Core.Formats;

public sealed class TXTFactory : IDocumentFactory
{
    public DocumentLoader CreateLoader() => new TXTLoader();

    public DocumentSaver CreateSaver() => new TXTSaver();
}
