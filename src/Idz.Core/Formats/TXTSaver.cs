using System.Text;
using Idz.Core.Files;

namespace Idz.Core.Formats;

public sealed class TXTSaver : DocumentSaver
{
    public override void Write(Stream stream, TextDocument document)
    {
        using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        foreach (var line in document.Lines)
        {
            writer.WriteLine(line);
        }
    }
}
