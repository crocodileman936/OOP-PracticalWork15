using System.Text;

namespace Core.Text;

public class HeaderText : ContainerText
{
    public string Title => Name;
    public int Rank { get; set; }
    public string RenderMode { get; set; } = "markdown"; // markdown or html

    public HeaderText(string title, int rank = 0, string? id = null, string renderMode = "markdown") 
        : base(title, id)
    {
        Rank = Math.Max(0, rank);
        RenderMode = renderMode;
    }

    public override string Render(int indentLevel = 0, bool includeId = false)
    {
        var sb = new StringBuilder();
        string indent = new string(' ', indentLevel * 3);
        string idPart = includeId ? $" [ID: {Id}]" : "";

        if (RenderMode == "html")
        {
            int tagLevel = Math.Clamp(Rank + 1, 1, 6);
            sb.AppendLine($"{indent}<h{tagLevel}{idPart}>{Title}</h{tagLevel}>");
        }
        else
        {
            string prefix = new string('#', Rank + 1);
            sb.AppendLine($"{indent}{prefix} {Title}{idPart}");
        }

        foreach (var child in _children)
        {
            sb.AppendLine(child.Render(indentLevel + 1, includeId));
        }

        return sb.ToString().TrimEnd();
    }

    public override IText Clone()
    {
        var clone = new HeaderText(Title, Rank, $"{Id}_copy", RenderMode);
        foreach (var child in _children)
        {
            clone.Add(child.Clone());
        }
        return clone;
    }
}