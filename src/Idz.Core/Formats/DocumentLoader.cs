using Idz.Core.Files;

namespace Idz.Core.Formats;

public abstract class DocumentLoader
{
    public TextDocument Load(string path)
    {
        var file = new FileInfo(path);
        try
        {
            using var stream = file.OpenRead();
            return new TextDocument(file.Name, file.Length, Read(stream));
        }
        catch (InvalidDataException)
        {
            throw new InvalidInputException("corrupted", file.Name);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidInputException("unreadable", file.Name);
        }
    }

    public abstract IReadOnlyList<string> Read(Stream stream);
}
