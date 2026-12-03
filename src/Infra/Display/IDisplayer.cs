namespace Infra.Display;

public interface IDisplayer
{
    void Display(IDisplayable displayable);
    void DisplayMessage(string message);
}