using HtmlAgilityPack;
using static Idz.Tests.HtmlAssertions;

namespace Idz.Tests;

public sealed class HtmlValidationTests
{
    [Theory]
    [InlineData("<html><body><p>текст</b></p></body></html>", HtmlParseErrorCode.TagNotOpened)]
    [InlineData("<html><body><p>текст", HtmlParseErrorCode.TagNotClosed)]
    [InlineData("<html><body><p><b><i>текст</b></i></p></body></html>", HtmlParseErrorCode.TagNotOpened)]
    public void ParseErrors_BrokenMarkup_AreDetected(string markup, HtmlParseErrorCode code)
    {
        // Arrange
        var html = markup;

        // Act
        var document = Parse(html);

        // Assert
        Assert.Contains(document.ParseErrors, error => error.Code == code);
    }
}
