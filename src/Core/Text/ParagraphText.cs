namespace Core.Text;

public class ParagraphText : LeafText
{
    public string RenderMode { get; set; } = "markdown";

    public ParagraphText(string name, string content, string? id = null, string renderMode = "markdown") 
        : base(name, content, id)
    {
        RenderMode = renderMode;
    }

    public override string Render(int indentLevel = 0, bool includeId = false)
    {
        string indent = new string(' ', indentLevel * 3);
        string idPart = includeId ? $" [ID: {Id}]" : "";

        if (RenderMode == "html")
        {
            return $"{indent}<p{idPart}>{Content}</p>";
        }

        return $"{indent}{Content}{idPart}";
    }

    public override IText Clone()
    {
        return new ParagraphText(Name, Content, $"{Id}_copy", RenderMode);
    }
}