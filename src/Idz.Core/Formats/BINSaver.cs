using System.Text;
using Idz.Core.Files;

namespace Idz.Core.Formats;

public sealed class BINSaver : DocumentSaver
{
    public override void Write(Stream stream, TextDocument document)
    {
        using var writer = new BinaryWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        writer.Write(Encoding.ASCII.GetBytes(BinaryFormat.Signature));
        writer.Write(BinaryFormat.Version);
        writer.Write(document.Title);
        writer.Write(document.Lines.Count);
        foreach (var line in document.Lines)
        {
            writer.Write(line);
        }
    }
}
