namespace Core.Text;

public interface IText
{
    string Id { get; }
    string Name { get; set; }
    ContainerText? Parent { get; set; }
    string Render(int indentLevel = 0, bool includeId = false);
    IText Clone();
}