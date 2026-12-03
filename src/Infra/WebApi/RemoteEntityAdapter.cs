using Core.Game;
using Core.Text;
using Infra.WebApi.Models;

namespace Infra.WebApi;

/// <summary>
/// Adapter translating external API data into domain Character, Item, and Text composite structures.
/// </summary>
public static class RemoteEntityAdapter
{
    public static Character ToDomainCharacter(RemoteCharacterDto dto)
    {
        string id = dto.name.ToLower().Replace(" ", "_");
        // Calculate balanced stats based on rarity and weapon type
        int baseHp = 100 + (dto.rarity * 10);
        int baseArmor = 6 + dto.rarity;
        int baseAttack = 15 + (dto.rarity * 2);

        Character character;
        bool isMage = dto.weapon.Equals("Catalyst", StringComparison.OrdinalIgnoreCase) ||
                      dto.vision.Equals("Hydro", StringComparison.OrdinalIgnoreCase);

        if (isMage)
        {
            character = new Mage(id, dto.name, baseHp, baseArmor, baseAttack);
        }
        else
        {
            character = new Warrior(id, dto.name, baseHp + 20, baseArmor + 2, baseAttack);
        }

        foreach (var st in dto.skillTalents)
        {
            string skillId = st.name.ToLower().Replace(" ", "_");
            character.AddAbility(new Ability(skillId, st.name, power: 25 + (dto.rarity * 3), cost: 20, st.description));
        }

        return character;
    }

    public static Item ToDomainItem(RemoteWeaponDto dto)
    {
        string id = dto.name.ToLower().Replace(" ", "_");
        int bonusAtk = dto.baseAttack / 4;
        int bonusHp = dto.rarity * 5;
        int bonusArmor = dto.rarity;

        return new Item(id, dto.name, bonusHealth: bonusHp, bonusArmor: bonusArmor, bonusAttack: bonusAtk);
    }

    /// <summary>
    /// Requirement 3: Build a structured text document (TextLib / Composite) representing a character dossier.
    /// </summary>
    public static RootText BuildCharacterDossierText(RemoteCharacterDto charDto, RemoteWeaponDto? weaponDto = null)
    {
        var builder = new TextBuilder();

        builder
            .BeginSection($"Досьє персонажа: {charDto.name} [{charDto.rarity}★]", rank: 0)
                .AddParagraph("desc", $"{charDto.title}. {charDto.description}")
                .AddParagraph("attr", $"Стихія: {charDto.vision} | Зброя: {charDto.weapon} | Регіон: {charDto.nation}")
                
                .BeginSection("Бойові здібності та таланти", rank: 1);

        foreach (var skill in charDto.skillTalents)
        {
            builder.AddParagraph($"skill_{skill.name}", $"• {skill.name} ({skill.unlock}): {skill.description}");
        }

        builder.EndSection();

        if (weaponDto != null)
        {
            builder.BeginSection($"Екіпірована зброя: {weaponDto.name}", rank: 1)
                .AddParagraph("wpn_info", $"Тип: {weaponDto.type} ({weaponDto.rarity}★) | Базова атака: +{weaponDto.baseAttack} | Додатково: {weaponDto.subStat}")
                .EndSection();
        }

        builder.EndSection();
        return builder.Build();
    }
}