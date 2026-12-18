namespace Idz.Core.Documents;

public abstract class DocumentSaver
{
    public abstract string Format { get; }

    public abstract void Write(Stream stream, Document document);
}
