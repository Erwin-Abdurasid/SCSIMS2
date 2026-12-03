using Microsoft.AspNetCore.Components;
using SCSIMS2.Web.Services;

namespace SCSIMS2.Tests.Web.Services;

public class HTMLParserServiceTests
{
    private readonly HTMLParserService _html;

    public HTMLParserServiceTests()
    {
        _html = new HTMLParserService();
    }

    [Fact]
    public void MarkupParserTest()
    {
        // Arrange
        string toBeMarkup = "I want to be markup";

        // Act
        var iAmMarkup = _html.MarkupParser(toBeMarkup);

        // Assert
        Assert.NotNull(iAmMarkup);
        Assert.IsType<MarkupString>(iAmMarkup);
        Assert.Equal("I want to be markup", iAmMarkup.Value);
    }
}
