namespace Idz.Core.Formats;

public interface IDocumentFactory
{
    DocumentLoader CreateLoader();

    DocumentSaver CreateSaver();
}
