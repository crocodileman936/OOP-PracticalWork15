namespace Core.Text;

public abstract class LeafText : TextNode
{
    public string Content { get; set; }

    protected LeafText(string name, string content, string? id = null) : base(name, id)
    {
        Content = content ?? string.Empty;
    }
}