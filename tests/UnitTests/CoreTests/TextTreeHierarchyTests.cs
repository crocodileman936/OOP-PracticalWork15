using Core.Text;
using Xunit;

namespace UnitTests.CoreTests;

public class TextTreeHierarchyTests
{
    [Fact]
    public void ContainerText_AddChild_SetsParentRelationship()
    {
        // Arrange
        var root = new RootText();
        var header = new HeaderText("Section 1", rank: 0);
        var paragraph = new ParagraphText("p1", "Hello World");

        // Act
        root.Add(header);
        header.Add(paragraph);

        // Assert
        Assert.Equal(root, header.Parent);
        Assert.Equal(header, paragraph.Parent);
        Assert.Contains(paragraph, header.Children);
    }

    [Fact]
    public void ContainerText_RemoveByName_RemovesTargetAndClearsParent()
    {
        // Arrange
        var container = new HeaderText("Container", rank: 0);
        var link = new LinkText("my_link", "Docs", "https://example.com");
        container.Add(link);

        // Act
        bool removed = container.RemoveByName("my_link");

        // Assert
        Assert.True(removed);
        Assert.Null(link.Parent);
        Assert.DoesNotContain(link, container.Children);
    }

    [Fact]
    public void TextBuilder_FluentConstruction_BuildsValidHierarchy()
    {
        // Arrange
        var builder = new TextBuilder();

        // Act
        builder
            .BeginSection("Architecture", rank: 0)
                .AddParagraph("p1", "Clean Architecture separates concerns.")
                .AddLink("link1", "Read more", "https://clean-arch.org")
            .EndSection();

        RootText doc = builder.Build();

        // Assert
        Assert.Single(doc.Children);
        var section = Assert.IsType<HeaderText>(doc.Children[0]);
        Assert.Equal("Architecture", section.Title);
        Assert.Equal(2, section.Children.Count);
    }

    [Fact]
    public void RootText_GetTableOfContents_ExtractsHeaderLevelsWithIndent()
    {
        // Arrange
        var root = new RootText();
        var h1 = new HeaderText("Introduction", rank: 0);
        var h2 = new HeaderText("Background", rank: 1);
        h1.Add(h2);
        root.Add(h1);

        // Act
        string toc = root.GetTableOfContents();

        // Assert
        Assert.Contains("=== TABLE OF CONTENTS ===", toc);
        Assert.Contains("Introduction", toc);
        Assert.Contains("Background", toc);
    }
}