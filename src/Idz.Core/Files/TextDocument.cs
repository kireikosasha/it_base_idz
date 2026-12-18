using System.Text;

namespace Idz.Core.Files;

public sealed record TextDocument(string Name, long SizeBytes, IReadOnlyList<string> Lines)
{
    public int Characters => Lines.Sum(line => line.Length);

    public string Title => Path.GetFileNameWithoutExtension(Name);

    public IEnumerable<string> Paragraphs => Lines.Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Trim());

    public static TextDocument Of(string name, IReadOnlyList<string> lines) =>
        new(name, Encoding.UTF8.GetByteCount(string.Join(Environment.NewLine, lines)), lines);
}
