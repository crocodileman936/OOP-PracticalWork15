namespace Core.Models;

public record ItemModel(string Id, string Name, int BonusHealth, int BonusArmor, int BonusAttack);

public record AbilityModel(string Id, string Name, int Power, int Cost, string Description);

public record CharacterStateModel(
    string Id,
    string Name,
    string CharacterType,
    int MaxHealth,
    int CurrentHealth,
    int BaseArmor,
    int BaseAttack,
    int Resource,
    List<ItemModel> EquippedItems,
    List<AbilityModel> Abilities
);

public record GameStateModel(
    int TurnNumber,
    List<CharacterStateModel> Characters,
    List<ItemModel> CatalogItems,
    List<AbilityModel> CatalogAbilities
);