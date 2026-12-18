namespace Idz.Core.Files;

public sealed class TextFileReader : ITextFileReader
{
    public TextDocument Read(string path)
    {
        var file = new FileInfo(path);
        try
        {
            using TextReader reader = file.OpenText();
            var lines = new List<string>();
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return new(file.Name, file.Length, lines);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidInputException("unreadable", file.Name);
        }
    }
}
