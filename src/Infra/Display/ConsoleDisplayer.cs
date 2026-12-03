namespace Infra.Display;

public class ConsoleDisplayer : IDisplayer
{
    public void Display(IDisplayable displayable)
    {
        Console.WriteLine(displayable.ToDisplayText());
    }

    public void DisplayMessage(string message)
    {
        Console.WriteLine(message);
    }
}