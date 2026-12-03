namespace Core.Game.Combat;

public class CombatAttributes
{
    public int MaxHealth { get; set; }
    public int CurrentHealth { get; set; }
    public int BaseArmor { get; set; }
    public int BaseAttack { get; set; }
    public double PhysicalResist { get; set; } // 0.0 to 1.0 (e.g. 0.15 = 15%)
    public double MagicResist { get; set; }    // 0.0 to 1.0 (e.g. 0.20 = 20%)
    public double ResPen { get; set; }         // Resistance penetration
    public int Speed { get; set; }             // Determines turn order
    public int ProficiencyBonus { get; set; } = 1;
    public List<int> ActiveBuffs { get; } = new();
    public List<int> ActiveDebuffs { get; } = new();

    public CombatAttributes(int health, int armor, int attack, int speed = 100, double physRes = 0.1, double magRes = 0.1)
    {
        MaxHealth = Math.Max(1, health);
        CurrentHealth = MaxHealth;
        BaseArmor = Math.Max(0, armor);
        BaseAttack = Math.Max(1, attack);
        Speed = Math.Max(1, speed);
        PhysicalResist = Math.Clamp(physRes, 0.0, 0.9);
        MagicResist = Math.Clamp(magRes, 0.0, 0.9);
    }
}