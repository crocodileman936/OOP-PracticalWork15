namespace Core.Game;

public class Item
{
    public string Id { get; }
    public string Name { get; }
    public int BonusHealth { get; }
    public int BonusArmor { get; }
    public int BonusAttack { get; }

    public Item(string id, string name, int bonusHealth = 0, int bonusArmor = 0, int bonusAttack = 0)
    {
        Id = id;
        Name = name;
        BonusHealth = Math.Max(0, bonusHealth);
        BonusArmor = Math.Max(0, bonusArmor);
        BonusAttack = Math.Max(0, bonusAttack);
    }

    public override string ToString()
    {
        return $"[{Id}] {Name} (HP +{BonusHealth}, Armor +{BonusArmor}, ATK +{BonusAttack})";
    }
}