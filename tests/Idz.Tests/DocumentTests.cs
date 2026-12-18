using Idz.Core.Documents;

namespace Idz.Tests;

public sealed class DocumentTests : IDisposable
{
    private readonly string _folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"lab12_{Guid.NewGuid():N}")).FullName;

    [Theory]
    [InlineData("doc.txt", typeof(TXTDocument), typeof(TXTSaver))]
    [InlineData("doc.html", typeof(HTMLDocument), typeof(HTMLSaver))]
    [InlineData("doc.bin", typeof(BINDocument), typeof(BINSaver))]
    public void Save_ByExtension_UsesSaverCreatedByFactoryMethod(string name, Type documentType, Type saverType)
    {
        // Arrange
        var path = Path.Combine(_folder, name);
        var document = DocumentFormats.For(path, new[] { "Перший рядок", "Другий рядок" });

        // Act
        var saver = document.Save(path);

        // Assert
        Assert.IsType(documentType, document);
        Assert.IsType(saverType, saver);
        Assert.True(new FileInfo(path).Length > 0);
    }

    [Fact]
    public void Save_Txt_WritesLinesUnchanged()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.txt");
        var lines = new[] { "  перший", string.Empty, "третій <p>" };

        // Act
        new TXTDocument("doc", lines).Save(path);

        // Assert
        Assert.Equal(lines, File.ReadAllLines(path));
    }

    [Fact]
    public void Save_Bin_WritesSignatureTitleAndLines()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.bin");
        var lines = new[] { "перший", "другий" };

        // Act
        new BINDocument("doc", lines).Save(path);

        // Assert
        using var reader = new BinaryReader(File.OpenRead(path));
        Assert.Equal(BINSaver.Signature, new string(reader.ReadChars(BINSaver.Signature.Length)));
        Assert.Equal(BINSaver.Version, reader.ReadByte());
        Assert.Equal("doc", reader.ReadString());
        Assert.Equal(lines.Length, reader.ReadInt32());
        Assert.Equal(lines, new[] { reader.ReadString(), reader.ReadString() });
    }

    public void Dispose() => Directory.Delete(_folder, true);
}
