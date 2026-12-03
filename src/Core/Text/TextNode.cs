namespace Core.Text;

public abstract class TextNode : IText
{
    private static int _idCounter = 1;

    public string Id { get; protected set; }
    public string Name { get; set; }
    public ContainerText? Parent { get; set; }

    protected TextNode(string name, string? id = null)
    {
        Id = id ?? $"node_{_idCounter++}";
        Name = name;
    }

    public abstract string Render(int indentLevel = 0, bool includeId = false);
    public abstract IText Clone();

    public override string ToString() => Render();
}