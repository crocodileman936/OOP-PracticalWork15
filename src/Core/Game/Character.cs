using Core.Game.Combat;

namespace Core.Game;

public abstract class Character
{
    protected int _currentHealth;
    protected int _maxHealth;
    protected readonly List<Item> _equippedItems = new();
    protected readonly List<Ability> _abilities = new();

    public string Id { get; }
    public string Name { get; }
    public int BaseArmor { get; protected set; }
    public int BaseAttack { get; protected set; }
    public bool IsDefending { get; protected set; }

    // Характеристики швидкості та резистів для Практичної 14
    public int Speed { get; set; } = 100;
    public double PhysicalResist { get; set; } = 0.10;
    public double MagicResist { get; set; } = 0.10;
    public double ResPen { get; set; } = 0.05;
    public double ProficiencyBonus { get; set; } = 1.0;
    public List<int> ActiveBuffs { get; } = new();
    public List<int> ActiveDebuffs { get; } = new();

    public int MaxHealth => _maxHealth;

    public int CurrentHealth
    {
        get => _currentHealth;
        protected set => _currentHealth = Math.Clamp(value, 0, _maxHealth);
    }

    public bool IsAlive => _currentHealth > 0;

    public IReadOnlyList<Item> EquippedItems => _equippedItems.AsReadOnly();
    public IReadOnlyList<Ability> Abilities => _abilities.AsReadOnly();

    public int TotalArmor => BaseArmor + _equippedItems.Sum(i => i.BonusArmor);
    public int TotalAttack => BaseAttack + _equippedItems.Sum(i => i.BonusAttack);

    protected Character(string id, string name, int health, int armor, int attack, int speed = 100)
    {
        Id = id;
        Name = name;
        _maxHealth = Math.Max(1, health);
        _currentHealth = _maxHealth;
        BaseArmor = Math.Max(0, armor);
        BaseAttack = Math.Max(1, attack);
        Speed = Math.Max(1, speed);
    }

    public void EquipItem(Item item, Action<string>? log = null)
    {
        if (item == null) return;
        _equippedItems.Add(item);
        _maxHealth += item.BonusHealth;
        CurrentHealth += item.BonusHealth;
        log?.Invoke($"[EQUIP] {Name} equipped {item.Name}!");
    }

    public void Defend(Action<string>? log = null)
    {
        IsDefending = true;
        log?.Invoke($"[DEFENSE] {Name} braces for impact (armor +50% on next hit)!");
    }

    public void ResetDefense()
    {
        IsDefending = false;
    }

    public virtual int Attack(Character target, Action<string>? log = null)
    {
        if (!IsAlive) return 0;

        // Використання формули фізичної шкоди з урахуванням броні та резистів
        int damage = CombatCalculator.CalculatePhysicalDamage(this, target);
        log?.Invoke($"[ATTACK] {Name} strikes {target.Name} (calculated: {damage} physical damage).");
        int actual = target.ApplyDirectDamage(damage, log);
        ResetDefense();
        return actual;
    }

    public virtual int TakeDamage(int rawDamage, Action<string>? log = null)
    {
        // Зворотна сумісність зі старими тестами
        int effectiveArmor = TotalArmor;
        if (IsDefending)
        {
            effectiveArmor = (int)(effectiveArmor * 1.5) + 5;
            ResetDefense();
        }

        int afterArmor = Math.Max(0, rawDamage - effectiveArmor);
        int finalDamage = Math.Max(1, (int)Math.Round(afterArmor * (1.0 - PhysicalResist)));
        return ApplyDirectDamage(finalDamage, log);
    }

    public virtual int ApplyDirectDamage(int damage, Action<string>? log = null)
    {
        int actualDamage = Math.Max(1, damage);
        CurrentHealth -= actualDamage;

        log?.Invoke($" > {Name} takes {actualDamage} damage. HP: {CurrentHealth}/{MaxHealth}");

        if (!IsAlive)
        {
            log?.Invoke($" >>> {Name} has fallen in battle! <<<");
        }

        return actualDamage;
    }

    public virtual void Heal(int amount, Action<string>? log = null)
    {
        if (!IsAlive || amount <= 0) return;
        CurrentHealth += amount;
        log?.Invoke($"[HEAL] {Name} restored {amount} HP. HP: {CurrentHealth}/{MaxHealth}");
    }

    public void AddAbility(Ability ability, Action<string>? log = null)
    {
        if (ability != null && !_abilities.Any(a => a.Id == ability.Id))
        {
            _abilities.Add(ability);
            log?.Invoke($"[ABILITY] {Name} learned {ability.Name}!");
        }
    }

    public abstract bool ExecuteAbility(string abilityId, Character target, Action<string>? log = null);
    public abstract int GetResource();
    public abstract void SetState(int currentHealth, int resource);
}