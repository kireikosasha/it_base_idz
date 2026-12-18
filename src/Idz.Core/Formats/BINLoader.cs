using System.Text;

namespace Idz.Core.Formats;

public sealed class BINLoader : DocumentLoader
{
    public override IReadOnlyList<string> Read(Stream stream)
    {
        using var reader = new BinaryReader(stream, new UTF8Encoding(false), leaveOpen: true);
        try
        {
            var signature = Encoding.ASCII.GetString(reader.ReadBytes(BinaryFormat.Signature.Length));
            if (signature != BinaryFormat.Signature || reader.ReadByte() != BinaryFormat.Version)
            {
                throw new InvalidDataException();
            }

            reader.ReadString();
            var count = reader.ReadInt32();
            if (count < 0)
            {
                throw new InvalidDataException();
            }

            var lines = new List<string>();
            for (var i = 0; i < count; i++)
            {
                lines.Add(reader.ReadString());
            }

            return lines;
        }
        catch (Exception e) when (e is EndOfStreamException or FormatException)
        {
            throw new InvalidDataException(e.Message, e);
        }
    }
}
