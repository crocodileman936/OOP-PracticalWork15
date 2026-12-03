using System.Text.Json;
using Core.Game;
using Core.Models;

namespace Infra.Data;

public class JsonGameRepository : IGameRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public void Save(Game game, string filePath)
    {
        var state = new GameStateModel(
            TurnNumber: game.TurnNumber,
            Characters: game.Participants.Select(c => new CharacterStateModel(
                c.Id,
                c.Name,
                c is Mage ? "mage" : "warrior",
                c.MaxHealth,
                c.CurrentHealth,
                c.BaseArmor,
                c.BaseAttack,
                c.GetResource(),
                c.EquippedItems.Select(i => new ItemModel(i.Id, i.Name, i.BonusHealth, i.BonusArmor, i.BonusAttack)).ToList(),
                c.Abilities.Select(a => new AbilityModel(a.Id, a.Name, a.Power, a.Cost, a.Description)).ToList()
            )).ToList(),
            CatalogItems: game.ItemCatalog.Select(i => new ItemModel(i.Id, i.Name, i.BonusHealth, i.BonusArmor, i.BonusAttack)).ToList(),
            CatalogAbilities: game.AbilityCatalog.Select(a => new AbilityModel(a.Id, a.Name, a.Power, a.Cost, a.Description)).ToList()
        );

        string json = JsonSerializer.Serialize(state, Options);
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.WriteAllText(filePath, json);
    }

    public void Load(Game game, string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл збереження не знайдено: {filePath}");
        }

        string json = File.ReadAllText(filePath);
        var state = JsonSerializer.Deserialize<GameStateModel>(json, Options);
        if (state == null) return;

        game.ClearAll();
        game.SetTurn(state.TurnNumber);

        foreach (var im in state.CatalogItems)
        {
            game.RegisterItem(new Item(im.Id, im.Name, im.BonusHealth, im.BonusArmor, im.BonusAttack));
        }

        foreach (var am in state.CatalogAbilities)
        {
            game.RegisterAbility(new Ability(am.Id, am.Name, am.Power, am.Cost, am.Description));
        }

        foreach (var cs in state.Characters)
        {
            Character c = cs.CharacterType == "mage"
                ? new Mage(cs.Id, cs.Name, cs.MaxHealth, cs.BaseArmor, cs.BaseAttack)
                : new Warrior(cs.Id, cs.Name, cs.MaxHealth, cs.BaseArmor, cs.BaseAttack);

            foreach (var itemModel in cs.EquippedItems)
            {
                c.EquipItem(new Item(itemModel.Id, itemModel.Name, itemModel.BonusHealth, itemModel.BonusArmor, itemModel.BonusAttack));
            }

            foreach (var abModel in cs.Abilities)
            {
                c.AddAbility(new Ability(abModel.Id, abModel.Name, abModel.Power, abModel.Cost, abModel.Description));
            }

            c.SetState(cs.CurrentHealth, cs.Resource);
            game.RegisterCharacter(c);
        }
    }
}