using Idz.Core;
using Idz.Core.Formats;

namespace Idz.Tests;

public sealed class FactoryTests
{
    [Theory]
    [InlineData("doc.txt", typeof(TXTFactory), typeof(TXTLoader), typeof(TXTSaver))]
    [InlineData("doc.html", typeof(HTMLFactory), typeof(HTMLLoader), typeof(HTMLSaver))]
    [InlineData("DOC.HTM", typeof(HTMLFactory), typeof(HTMLLoader), typeof(HTMLSaver))]
    [InlineData("doc.bin", typeof(BINFactory), typeof(BINLoader), typeof(BINSaver))]
    public void FactoryFor_KnownExtension_CreatesMatchingFamily(string path, Type factoryType, Type loaderType, Type saverType)
    {
        // Arrange
        var file = path;

        // Act
        var factory = DocumentFormats.FactoryFor(file);

        // Assert
        Assert.IsType(factoryType, factory);
        Assert.IsType(loaderType, factory.CreateLoader());
        Assert.IsType(saverType, factory.CreateSaver());
    }

    [Fact]
    public void FactoryFor_UnknownExtension_ThrowsUnsupported()
    {
        // Arrange
        var file = "doc.docx";

        // Act
        var error = Assert.Throws<InvalidInputException>(() => DocumentFormats.FactoryFor(file));

        // Assert
        Assert.Equal("unsupported", error.Key);
    }
}
