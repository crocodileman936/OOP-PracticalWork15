using System.Text;

namespace Core.Text;

public class RootText : ContainerText
{
    public RootText() : base("root", "root_doc")
    {
    }

    public override string Render(int indentLevel = 0, bool includeId = false)
    {
        var sb = new StringBuilder();
        if (includeId)
        {
            sb.AppendLine($"[ID: {Id}] Document Root");
        }
        foreach (var child in _children)
        {
            sb.AppendLine(child.Render(indentLevel, includeId));
        }
        return sb.ToString().TrimEnd();
    }

    public string GetTableOfContents()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== TABLE OF CONTENTS ===");
        CollectHeaders(this, sb, 0);
        return sb.ToString();
    }

    private void CollectHeaders(ContainerText container, StringBuilder sb, int depth)
    {
        foreach (var child in container.Children)
        {
            if (child is HeaderText header)
            {
                string indent = new string(' ', depth * 3);
                sb.AppendLine($"{indent}• {header.Title} [ID: {header.Id}] (Rank {header.Rank})");
                CollectHeaders(header, sb, depth + 1);
            }
            else if (child is ContainerText innerContainer)
            {
                CollectHeaders(innerContainer, sb, depth);
            }
        }
    }

    public override IText Clone()
    {
        var clone = new RootText();
        foreach (var child in _children)
        {
            clone.Add(child.Clone());
        }
        return clone;
    }
}