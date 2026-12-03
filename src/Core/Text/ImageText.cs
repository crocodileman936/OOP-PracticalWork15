namespace Core.Text;

public class ImageText : LeafText
{
    public string SourceUrl { get; set; }
    public string RenderMode { get; set; } = "markdown";

    public ImageText(string name, string altText, string sourceUrl, string? id = null, string renderMode = "markdown") 
        : base(name, altText, id)
    {
        SourceUrl = sourceUrl;
        RenderMode = renderMode;
    }

    public override string Render(int indentLevel = 0, bool includeId = false)
    {
        string indent = new string(' ', indentLevel * 3);
        string idPart = includeId ? $" [ID: {Id}]" : "";

        if (RenderMode == "html")
        {
            char q = '"';
            return $"{indent}<img src={q}{SourceUrl}{q} alt={q}{Content}{q}{idPart} />";
        }

        return $"{indent}![{Content}]({SourceUrl}){idPart}";
    }

    public override IText Clone()
    {
        return new ImageText(Name, Content, SourceUrl, $"{Id}_copy", RenderMode);
    }
}
