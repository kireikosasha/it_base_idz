using System.Text;

namespace Idz.Core.Documents;

public sealed class BINSaver : DocumentSaver
{
    public const string Signature = "OPIDOC";
    public const byte Version = 1;

    public override string Format => "BIN";

    public override void Write(Stream stream, Document document)
    {
        using var writer = new BinaryWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        writer.Write(Encoding.ASCII.GetBytes(Signature));
        writer.Write(Version);
        writer.Write(document.Title);
        writer.Write(document.Lines.Count);
        foreach (var line in document.Lines)
        {
            writer.Write(line);
        }
    }
}
