namespace Core.Game.Patterns.Behavioral;

/// <summary>
/// Command Pattern (Behavioral): Encapsulates requests as objects, enabling parameterized actions and undo execution.
/// </summary>
public interface IBattleCommand
{
    string Description { get; }
    void Execute();
    void Undo();
}

public class AttackBattleCommand : IBattleCommand
{
    private readonly Character _attacker;
    private readonly Character _target;
    private readonly IAttackStrategy _strategy;
    private readonly Action<string>? _logger;
    private int _damageDealt;

    public string Description => $"Attack: {_attacker.Name} -> {_target.Name} ({_strategy.StrategyName})";

    public AttackBattleCommand(Character attacker, Character target, IAttackStrategy strategy, Action<string>? logger = null)
    {
        _attacker = attacker;
        _target = target;
        _strategy = strategy;
        _logger = logger;
    }

    public void Execute()
    {
        int raw = _strategy.CalculateDamage(_attacker, _target);
        _logger?.Invoke($"[COMMAND ATTACK] {_attacker.Name} uses {_strategy.StrategyName} strike ({raw} power)!");
        _damageDealt = _target.TakeDamage(raw, _logger);
    }

    public void Undo()
    {
        _logger?.Invoke($"[COMMAND UNDO] Undoing attack damage (+{_damageDealt} HP to {_target.Name})...");
        _target.Heal(_damageDealt, _logger);
    }
}

public class BattleCommandManager
{
    private readonly Stack<IBattleCommand> _commandHistory = new();

    public void ExecuteCommand(IBattleCommand command)
    {
        command.Execute();
        _commandHistory.Push(command);
    }

    public bool CanUndo => _commandHistory.Count > 0;

    public bool UndoLast()
    {
        if (_commandHistory.Count == 0) return false;
        var cmd = _commandHistory.Pop();
        cmd.Undo();
        return true;
    }
}