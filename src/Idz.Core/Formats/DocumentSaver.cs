using Idz.Core.Files;

namespace Idz.Core.Formats;

public abstract class DocumentSaver
{
    public void Save(string path, TextDocument document)
    {
        try
        {
            using var stream = File.Create(path);
            Write(stream, document);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidInputException("unwritable", Path.GetFileName(path));
        }
    }

    public abstract void Write(Stream stream, TextDocument document);
}
