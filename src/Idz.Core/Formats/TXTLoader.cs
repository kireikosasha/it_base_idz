using System.Text;

namespace Idz.Core.Formats;

public sealed class TXTLoader : DocumentLoader
{
    public override IReadOnlyList<string> Read(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, true, leaveOpen: true);
        var lines = new List<string>();
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            lines.Add(line);
        }

        return lines;
    }
}
