using Core.Text;
using Core.Text.Factories;
using Xunit;

namespace UnitTests.CoreTests;

/// <summary>
/// Verifies compliance with Creational Design Patterns:
/// 1. Abstract Factory (MarkdownTextFactory vs HtmlTextFactory)
/// 2. Builder (TextBuilder parameterized by factory)
/// 3. Prototype (Deep clone of text nodes and containers)
/// 4. Singleton (DocumentSessionManager thread-safe unique instance)
/// </summary>
public class CreationalPatternsTests
{
    [Fact]
    public void AbstractFactory_HtmlTextFactory_CreatesHtmlFormattedNodes()
    {
        // Arrange
        ITextElementFactory factory = new HtmlTextFactory();

        // Act
        var header = factory.CreateHeader("Page Title", rank: 0);
        var paragraph = factory.CreateParagraph("p1", "Sample content");
        var link = factory.CreateLink("l1", "Google", "https://google.com");

        // Assert
        Assert.Equal("HTML", factory.FormatName);
        Assert.Equal("<h1>Page Title</h1>", header.Render());
        Assert.Equal("<p>Sample content</p>", paragraph.Render());
        Assert.Equal("<a href=\"https://google.com\">Google</a>", link.Render());
    }

    [Fact]
    public void AbstractFactory_MarkdownTextFactory_CreatesMarkdownFormattedNodes()
    {
        // Arrange
        ITextElementFactory factory = new MarkdownTextFactory();

        // Act
        var header = factory.CreateHeader("Section Title", rank: 1);
        var paragraph = factory.CreateParagraph("p1", "Sample text");

        // Assert
        Assert.Equal("Markdown", factory.FormatName);
        Assert.Equal("## Section Title", header.Render());
        Assert.Equal("Sample text", paragraph.Render());
    }

    [Fact]
    public void Builder_WithHtmlFactory_ConstructsFullHtmlTree()
    {
        // Arrange
        var builder = new TextBuilder(new HtmlTextFactory());

        // Act
        builder
            .BeginSection("Web Architecture", rank: 0)
                .AddParagraph("desc", "Clean multi-layered design.")
                .AddLink("spec", "W3C Standards", "https://w3.org")
            .EndSection();

        RootText doc = builder.Build();
        string rendered = doc.Render();

        // Assert
        Assert.Contains("<h1>Web Architecture</h1>", rendered);
        Assert.Contains("<p>Clean multi-layered design.</p>", rendered);
        Assert.Contains("<a href=\"https://w3.org\">W3C Standards</a>", rendered);
    }

    [Fact]
    public void Prototype_HeaderText_DeepClonesSubtreeWithNewIds()
    {
        // Arrange
        var originalHeader = new HeaderText("Original Section", rank: 0, "sec_orig");
        originalHeader.Add(new ParagraphText("p1", "Inner paragraph content"));
        originalHeader.Add(new LinkText("l1", "Docs", "https://docs.com"));

        // Act
        var cloned = (HeaderText)originalHeader.Clone();

        // Assert
        Assert.NotSame(originalHeader, cloned);
        Assert.Equal(originalHeader.Title, cloned.Title);
        Assert.Equal(originalHeader.Rank, cloned.Rank);
        Assert.Equal(2, cloned.Children.Count);
        Assert.NotEqual(originalHeader.Id, cloned.Id);
        Assert.Equal(cloned, cloned.Children[0].Parent);
    }

    [Fact]
    public void Singleton_DocumentSessionManager_ReturnsSameInstanceAcrossCalls()
    {
        // Act
        var instance1 = DocumentSessionManager.Instance;
        var instance2 = DocumentSessionManager.Instance;

        // Assert
        Assert.NotNull(instance1);
        Assert.Same(instance1, instance2);
        Assert.NotNull(instance1.ActiveDocument);
    }
}
