namespace Core.Text.Factories;

public interface ITextElementFactory
{
    string FormatName { get; }
    HeaderText CreateHeader(string title, int rank = 0, string? id = null);
    ParagraphText CreateParagraph(string name, string content, string? id = null);
    LinkText CreateLink(string name, string text, string url, string? id = null);
    ImageText CreateImage(string name, string altText, string sourceUrl, string? id = null);
}

public class MarkdownTextFactory : ITextElementFactory
{
    public string FormatName => "Markdown";

    public HeaderText CreateHeader(string title, int rank = 0, string? id = null) =>
        new HeaderText(title, rank, id, renderMode: "markdown");

    public ParagraphText CreateParagraph(string name, string content, string? id = null) =>
        new ParagraphText(name, content, id, renderMode: "markdown");

    public LinkText CreateLink(string name, string text, string url, string? id = null) =>
        new LinkText(name, text, url, id, renderMode: "markdown");

    public ImageText CreateImage(string name, string altText, string sourceUrl, string? id = null) =>
        new ImageText(name, altText, sourceUrl, id, renderMode: "markdown");
}

public class HtmlTextFactory : ITextElementFactory
{
    public string FormatName => "HTML";

    public HeaderText CreateHeader(string title, int rank = 0, string? id = null) =>
        new HeaderText(title, rank, id, renderMode: "html");

    public ParagraphText CreateParagraph(string name, string content, string? id = null) =>
        new ParagraphText(name, content, id, renderMode: "html");

    public LinkText CreateLink(string name, string text, string url, string? id = null) =>
        new LinkText(name, text, url, id, renderMode: "html");

    public ImageText CreateImage(string name, string altText, string sourceUrl, string? id = null) =>
        new ImageText(name, altText, sourceUrl, id, renderMode: "html");
}