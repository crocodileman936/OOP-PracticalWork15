namespace CLI.Rendering;

public class ConsoleRenderer : IRenderer
{
    public void Render(IRenderable renderable)
    {
        Console.WriteLine(renderable.ToFormattedText());
    }

    public void RenderMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void RenderHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==================================================");
        Console.WriteLine($"   {title.ToUpper()}");
        Console.WriteLine("==================================================");
        Console.ResetColor();
    }
}