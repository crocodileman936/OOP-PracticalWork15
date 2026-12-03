using CLI.Parsing;

namespace CLI.Strategies;

public interface ICommandStrategy
{
    string CategoryName { get; }
    bool CanHandle(string commandName);
    void Execute(ParsedArgs args, CliFacade cli);
    IEnumerable<(string Command, string Description)> GetCommandHelp();
}