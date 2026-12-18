using System.Text;

namespace Idz.Core.Documents;

public sealed class TXTSaver : DocumentSaver
{
    public override string Format => "TXT";

    public override void Write(Stream stream, Document document)
    {
        using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        foreach (var line in document.Lines)
        {
            writer.WriteLine(line);
        }
    }
}
