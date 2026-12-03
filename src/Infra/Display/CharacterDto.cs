using Core.Game;

namespace Infra.Display;

public class CharacterDto : IDisplayable
{
    public string Id { get; }
    public string Name { get; }
    public string ClassType { get; }
    public int HP { get; }
    public int MaxHP { get; }
    public int Armor { get; }
    public int Attack { get; }
    public int Resource { get; }
    public string ResourceName { get; }
    public bool Alive { get; }
    public List<string> Items { get; }
    public List<string> Abilities { get; }

    public CharacterDto(Character character)
    {
        Id = character.Id;
        Name = character.Name;
        ClassType = character is Mage ? "Mage" : "Warrior";
        HP = character.CurrentHealth;
        MaxHP = character.MaxHealth;
        Armor = character.TotalArmor;
        Attack = character.TotalAttack;
        Resource = character.GetResource();
        ResourceName = character is Mage ? "Mana" : "Rage";
        Alive = character.IsAlive;
        Items = character.EquippedItems.Select(i => i.Name).ToList();
        Abilities = character.Abilities.Select(a => $"{a.Name} ({a.Id})").ToList();
    }

    public string ToDisplayText()
    {
        var itemsStr = Items.Count == 0 ? "None" : string.Join(", ", Items);
        var abStr = Abilities.Count == 0 ? "None" : string.Join(", ", Abilities);
        return $"[{Id}] {Name} ({ClassType})\n  HP: {HP}/{MaxHP} | Armor: {Armor} | Attack: {Attack}\n  {ResourceName}: {Resource} | Status: {(Alive ? "Alive" : "Fallen")}\n  Items: {itemsStr}\n  Abilities: {abStr}";
    }
}