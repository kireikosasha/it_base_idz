namespace Idz.Core.Documents;

public static class DocumentFormats
{
    public static Document For(string path, IReadOnlyList<string> lines)
    {
        var title = Path.GetFileNameWithoutExtension(path);
        return Path.GetExtension(path).ToUpperInvariant() switch
        {
            ".HTML" or ".HTM" => new HTMLDocument(title, lines),
            ".BIN" => new BINDocument(title, lines),
            _ => new TXTDocument(title, lines),
        };
    }
}
