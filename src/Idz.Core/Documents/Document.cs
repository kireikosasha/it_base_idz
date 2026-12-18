namespace Idz.Core.Documents;

public abstract class Document
{
    protected Document(string title, IReadOnlyList<string> lines) => (Title, Lines) = (title, lines);

    public string Title { get; }

    public IReadOnlyList<string> Lines { get; }

    public IEnumerable<string> Paragraphs => Lines.Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Trim());

    public DocumentSaver Save(string path)
    {
        var saver = CreateSaver();
        try
        {
            using var stream = File.Create(path);
            saver.Write(stream, this);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidInputException("unwritable", Path.GetFileName(path));
        }

        return saver;
    }

    protected abstract DocumentSaver CreateSaver();
}
