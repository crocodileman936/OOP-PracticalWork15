using Core.Game;
using CLI.Parsing;
using CLI.Rendering;
using CLI.Strategies;

namespace CLI;

public class CliFacade
{
    private readonly List<ICommandStrategy> _strategies = new();
    private readonly IRenderer _renderer;
    private readonly ArgsParser _parser = new();

    public CliFacade(IRenderer renderer)
    {
        _renderer = renderer;
    }

    public void UseStrategy(ICommandStrategy strategy)
    {
        if (!_strategies.Contains(strategy))
        {
            _strategies.Add(strategy);
        }
    }

    public void ExecCommand(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return;

        var args = _parser.Parse(rawInput);
        bool handled = false;

        foreach (var strategy in _strategies)
        {
            if (strategy.CanHandle(args.CommandName))
            {
                strategy.Execute(args, this);
                handled = true;
                break;
            }
        }

        if (!handled)
        {
            _renderer.RenderMessage($"[ПОМИЛКА] Невідома команда '{args.CommandName}'. Введіть 'help' для перегляду списку.");
        }
    }

    public void Display(IRenderable renderable)
    {
        _renderer.Render(renderable);
    }

    public void DisplayMessage(string message)
    {
        _renderer.RenderMessage(message);
    }

    public IEnumerable<ICommandStrategy> GetStrategies() => _strategies;
}