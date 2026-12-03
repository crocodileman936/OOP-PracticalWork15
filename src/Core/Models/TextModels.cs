namespace Core.Models;

public record ParagraphModel(string Name, string Content, string? Id);
public record HeaderModel(string Name, int Rank, string? Id, List<TextNodeModel> Children);
public record LinkModel(string Name, string Text, string Url, string? Id);
public record ImageModel(string Name, string AltText, string SourceUrl, string? Id);

public record TextNodeModel(
    string Type,
    string Name,
    string? Id,
    string? Content,
    int? Rank,
    string? Url,
    List<TextNodeModel>? Children
);

public record DocumentModel(string Title, TextNodeModel Root);