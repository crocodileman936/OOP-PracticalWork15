namespace Core.Text;

public class LinkText : LeafText
{
    public string Url { get; set; }
    public string RenderMode { get; set; } = "markdown";

    public LinkText(string name, string text, string url, string? id = null, string renderMode = "markdown") 
        : base(name, text, id)
    {
        Url = url;
        RenderMode = renderMode;
    }

    public override string Render(int indentLevel = 0, bool includeId = false)
    {
        string indent = new string(' ', indentLevel * 3);
        string idPart = includeId ? $" [ID: {Id}]" : "";

        if (RenderMode == "html")
        {
            char q = '"';
            return $"{indent}<a href={q}{Url}{q}{idPart}>{Content}</a>";
        }

        return $"{indent}[{Content}]({Url}){idPart}";
    }

    public override IText Clone()
    {
        return new LinkText(Name, Content, Url, $"{Id}_copy", RenderMode);
    }
}
