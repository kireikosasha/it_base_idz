using System.Text;
using Idz.Core;
using Idz.Core.Files;
using Idz.Core.Formats;

namespace Idz.Tests;

public sealed class LoaderTests : IDisposable
{
    private readonly string _folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"idz_{Guid.NewGuid():N}")).FullName;

    [Theory]
    [InlineData("doc.txt")]
    [InlineData("doc.html")]
    [InlineData("doc.bin")]
    public void SaveThenLoad_SameFactory_RestoresParagraphs(string name)
    {
        // Arrange
        var path = Path.Combine(_folder, name);
        var lines = new[] { "Перший абзац", "Другий <абзац> & \"текст\"", "Кірейко О. І." };
        var factory = DocumentFormats.FactoryFor(path);

        // Act
        factory.CreateSaver().Save(path, TextDocument.Of(name, lines));
        var document = factory.CreateLoader().Load(path);

        // Assert
        Assert.Equal(lines, document.Lines);
        Assert.Equal(name, document.Name);
    }

    [Fact]
    public void TXTLoader_Text_IsReadUnchanged()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.txt");
        var lines = new[] { "   відступ", string.Empty, "<p>не тег</p>" };
        File.WriteAllLines(path, lines);

        // Act
        var document = new TXTLoader().Load(path);

        // Assert
        Assert.Equal(lines, document.Lines);
    }

    [Fact]
    public void HTMLLoader_DeclarativeTags_AreIgnoredAndParagraphsKept()
    {
        // Arrange
        var path = PreparedDocuments.PathOf("page.html");

        // Act
        var document = new HTMLLoader().Load(path);

        // Assert
        Assert.Equal(new[]
        {
            "Перший абзац з жирним словом.",
            "Рядок до розриву",
            "рядок після розриву",
            "Текст без тегу «p»",
            "Блок div",
        }, document.Lines);
    }

    [Fact]
    public void BINLoader_ForeignFile_ThrowsCorrupted()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.bin");
        File.WriteAllText(path, "це не двійковий документ", Encoding.UTF8);

        // Act
        var error = Assert.Throws<InvalidInputException>(() => new BINLoader().Load(path));

        // Assert
        Assert.Equal("corrupted", error.Key);
    }

    [Fact]
    public void BINLoader_TruncatedFile_ThrowsCorrupted()
    {
        // Arrange
        var path = Path.Combine(_folder, "doc.bin");
        new BINSaver().Save(path, TextDocument.Of("doc.bin", new[] { "перший", "другий" }));
        var bytes = File.ReadAllBytes(path);
        File.WriteAllBytes(path, bytes[..^4]);

        // Act
        var error = Assert.Throws<InvalidInputException>(() => new BINLoader().Load(path));

        // Assert
        Assert.Equal("corrupted", error.Key);
    }

    public void Dispose() => Directory.Delete(_folder, true);
}
