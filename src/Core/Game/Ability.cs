namespace Core.Game;

public class Ability
{
    public string Id { get; }
    public string Name { get; }
    public int Power { get; }
    public int Cost { get; }
    public string Description { get; }

    public Ability(string id, string name, int power, int cost, string description)
    {
        Id = id;
        Name = name;
        Power = power;
        Cost = cost;
        Description = description;
    }

    public override string ToString()
    {
        return $"[{Id}] {Name} (Power: {Power}, Cost: {Cost}) - {Description}";
    }
}