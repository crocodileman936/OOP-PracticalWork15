namespace CLI.Rendering;

public interface IRenderable
{
    string ToFormattedText();
}

public interface IRenderer
{
    void Render(IRenderable renderable);
    void RenderMessage(string message);
    void RenderHeader(string title);
}