using Core.Game.Combat;

namespace Core.Game;

public class Mage : Character
{
    private int _mana;
    public int MaxMana { get; } = 100;

    public int Mana
    {
        get => _mana;
        private set => _mana = Math.Clamp(value, 0, MaxMana);
    }

    public Mage(string id, string name, int health = 85, int armor = 4, int attack = 12, int speed = 110)
        : base(id, name, health, armor, attack, speed)
    {
        _mana = 60;
        PhysicalResist = 0.05;
        MagicResist = 0.25; // 25% магічного резисту для мага
        ResPen = 0.15;      // 15% проникнення магії
        ProficiencyBonus = 1.1;
        AddAbility(new Ability("pyroblast", "Pyroblast", power: 35, cost: 25, "Launches fire orb and restores HP."));
    }

    public override bool ExecuteAbility(string abilityId, Character target, Action<string>? log = null)
    {
        var ability = Abilities.FirstOrDefault(a => a.Id.Equals(abilityId, StringComparison.OrdinalIgnoreCase));
        if (ability == null || !IsAlive) return false;

        if (Mana < ability.Cost)
        {
            log?.Invoke($"[FAIL] {Name} lacks Mana ({Mana}/{ability.Cost}) for {ability.Name}!");
            return false;
        }

        Mana -= ability.Cost;
        log?.Invoke($"[ABILITY] {Name} casts [{ability.Name}] at {target.Name} (Mana left: {Mana})!");

        // Використовуємо формулу магічної шкоди з ТЗ практичної 14!
        int magicDmg = CombatCalculator.CalculateMagicDamage(this, target, ability);
        target.ApplyDirectDamage(magicDmg, log);
        Heal(8, log);
        return true;
    }

    public override int GetResource() => Mana;

    public override void SetState(int currentHealth, int resource)
    {
        CurrentHealth = currentHealth;
        Mana = resource;
    }
}