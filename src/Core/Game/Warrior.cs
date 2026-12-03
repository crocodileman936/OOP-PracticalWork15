using Core.Game.Combat;

namespace Core.Game;

public class Warrior : Character
{
    private int _rage;
    public int MaxRage { get; } = 100;

    public int Rage
    {
        get => _rage;
        private set => _rage = Math.Clamp(value, 0, MaxRage);
    }

    public Warrior(string id, string name, int health = 120, int armor = 10, int attack = 18, int speed = 95)
        : base(id, name, health, armor, attack, speed)
    {
        _rage = 35;
        PhysicalResist = 0.20; // 20% фізичного резисту для воїна
        MagicResist = 0.05;
        AddAbility(new Ability("shield_slam", "Shield Slam", power: 30, cost: 20, "Crushes enemy with shield."));
    }

    public override bool ExecuteAbility(string abilityId, Character target, Action<string>? log = null)
    {
        var ability = Abilities.FirstOrDefault(a => a.Id.Equals(abilityId, StringComparison.OrdinalIgnoreCase));
        if (ability == null || !IsAlive) return false;

        if (Rage < ability.Cost)
        {
            log?.Invoke($"[FAIL] {Name} lacks Rage ({Rage}/{ability.Cost}) for {ability.Name}!");
            return false;
        }

        Rage -= ability.Cost;
        log?.Invoke($"[ABILITY] {Name} executes [{ability.Name}] on {target.Name} (Rage left: {Rage})!");

        // Shield slam: фізична шкальована атака
        int raw = ability.Power + (TotalAttack / 2);
        int afterArmor = Math.Max(1, raw - target.TotalArmor);
        target.ApplyDirectDamage(afterArmor, log);
        return true;
    }

    public override int GetResource() => Rage;

    public override void SetState(int currentHealth, int resource)
    {
        CurrentHealth = currentHealth;
        Rage = resource;
    }
}