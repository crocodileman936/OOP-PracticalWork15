namespace Core.Game.Patterns.Behavioral;

/// <summary>
/// Strategy Pattern: Parameterizes combat calculation algorithms without altering character classes.
/// </summary>
public interface IAttackStrategy
{
    string StrategyName { get; }
    int CalculateDamage(Character attacker, Character target);
}

public class StandardAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Standard";

    public int CalculateDamage(Character attacker, Character target)
    {
        return attacker.TotalAttack;
    }
}

public class AggressiveAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Aggressive";

    public int CalculateDamage(Character attacker, Character target)
    {
        // 130% increased attack power
        return (int)(attacker.TotalAttack * 1.3);
    }
}

public class DefensiveAttackStrategy : IAttackStrategy
{
    public string StrategyName => "Defensive";

    public int CalculateDamage(Character attacker, Character target)
    {
        // 85% attack power, but grants attacker defense bonus
        attacker.Defend();
        return (int)(attacker.TotalAttack * 0.85);
    }
}