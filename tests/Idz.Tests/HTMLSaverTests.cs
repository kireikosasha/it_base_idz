using HtmlAgilityPack;
using Idz.Core.Files;
using Idz.Core.Formats;
using static Idz.Tests.HtmlAssertions;

namespace Idz.Tests;

public sealed class HTMLSaverTests
{
    private readonly HTMLSaver _saver = new();

    [Fact]
    public void Write_OneParagraph_CreatesValidHtmlWithSingleParagraph()
    {
        // Arrange
        var document = PreparedDocuments.Load(PreparedDocuments.OneParagraph);

        // Act
        var html = Parse(Save(_saver, document));

        // Assert
        Assert.False(html.ParseErrors.Any());
        Assert.Equal(document.Lines, Paragraphs(html));
    }

    [Fact]
    public void Write_SeveralParagraphs_PutsEveryParagraphIntoSeparateTag()
    {
        // Arrange
        var document = PreparedDocuments.Load(PreparedDocuments.SeveralParagraphs);
        var expected = new[]
        {
            "Документ можна зберегти у трьох форматах: TXT, HTML і BIN.",
            "Спеціальні символи HTML <p>, &amp; та \"лапки\" мають бути екрановані.",
            "Абзац з початковими й кінцевими пропусками.",
            "Останній абзац документа.",
        };

        // Act
        var html = Parse(Save(_saver, document));

        // Assert
        Assert.False(html.ParseErrors.Any());
        Assert.Equal(expected, Paragraphs(html));
        Assert.All(html.DocumentNode.Descendants("p"), p => Assert.Equal("body", p.ParentNode.Name));
    }

    [Fact]
    public void Write_EmptyDocument_CreatesValidHtmlWithEmptyBody()
    {
        // Arrange
        var document = PreparedDocuments.Load(PreparedDocuments.Empty);

        // Act
        var html = Parse(Save(_saver, document));

        // Assert
        Assert.False(html.ParseErrors.Any());
        Assert.Empty(document.Lines);
        Assert.NotNull(html.DocumentNode.SelectSingleNode("/html/body"));
        Assert.Empty(Paragraphs(html));
    }

    [Theory]
    [InlineData(PreparedDocuments.OneParagraph)]
    [InlineData(PreparedDocuments.SeveralParagraphs)]
    [InlineData(PreparedDocuments.Empty)]
    public void Write_AnyDocument_ContainsRequiredStructure(string name)
    {
        // Arrange
        var document = PreparedDocuments.Load(name);

        // Act
        var text = Save(_saver, document);
        var html = Parse(text);

        // Assert
        Assert.StartsWith("<!DOCTYPE html>", text, StringComparison.Ordinal);
        Assert.Equal("uk", html.DocumentNode.SelectSingleNode("/html").GetAttributeValue("lang", string.Empty));
        Assert.Equal("UTF-8", html.DocumentNode.SelectSingleNode("/html/head/meta").GetAttributeValue("charset", string.Empty));
        Assert.Equal(document.Title, html.DocumentNode.SelectSingleNode("/html/head/title").InnerText);
        Assert.Single(html.DocumentNode.Descendants("body"));
    }

    [Fact]
    public void Write_MarkupInText_IsEncodedAndNotParsedAsTags()
    {
        // Arrange
        var line = "<script>alert('x')</script> & <b>жирний</b>";
        var document = TextDocument.Of("<title>.html", new[] { line });

        // Act
        var html = Parse(Save(_saver, document));

        // Assert
        Assert.False(html.ParseErrors.Any());
        Assert.Empty(html.DocumentNode.Descendants("script"));
        Assert.Empty(html.DocumentNode.Descendants("b"));
        Assert.Equal(new[] { line }, Paragraphs(html));
        Assert.Equal("<title>", HtmlEntity.DeEntitize(html.DocumentNode.SelectSingleNode("/html/head/title").InnerText));
    }
}
