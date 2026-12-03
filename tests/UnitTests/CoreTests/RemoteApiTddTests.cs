using Core.Game;
using Core.Text;
using Infra.WebApi;
using Infra.WebApi.Models;
using UnitTests.Fixtures;
using Xunit;

namespace UnitTests.CoreTests;

/// <summary>
/// TDD test suite verifying remote entity retrieval, adapter mapping, and structured text generation.
/// Implements IClassFixture<ApiTestFixture> to share test context.
/// </summary>
public class RemoteApiTddTests : IClassFixture<ApiTestFixture>
{
    private readonly ApiTestFixture _fixture;

    public RemoteApiTddTests(ApiTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetCharacterNames_ReturnsNonEmptyList()
    {
        // Arrange
        var client = _fixture.ApiClient;

        // Act
        var names = await client.GetCharacterNamesAsync();

        // Assert
        Assert.NotNull(names);
        Assert.NotEmpty(names);
        Assert.Contains("diluc", names);
    }

    [Fact]
    public async Task GetCharacterAsync_Diluc_ReturnsValidDto()
    {
        // Arrange
        var client = _fixture.ApiClient;

        // Act
        var diluc = await client.GetCharacterAsync("diluc");

        // Assert
        Assert.NotNull(diluc);
        Assert.Equal("Diluc", diluc.name);
        Assert.Equal(5, diluc.rarity);
        Assert.NotEmpty(diluc.skillTalents);
    }

    [Fact]
    public void RemoteEntityAdapter_TranslatesDiluc_ToWarriorDomainEntity()
    {
        // Arrange
        var remoteDto = new RemoteCharacterDto
        {
            name = "Diluc",
            weapon = "Claymore",
            vision = "Pyro",
            rarity = 5,
            skillTalents = new List<RemoteSkillDto>
            {
                new() { name = "Dawn", description = "Summons phoenix", unlock = "Burst" }
            }
        };

        // Act
        Character warrior = RemoteEntityAdapter.ToDomainCharacter(remoteDto);

        // Assert
        Assert.IsType<Warrior>(warrior);
        Assert.Equal("Diluc", warrior.Name);
        Assert.True(warrior.MaxHealth >= 150);
        // Warrior has base ability 'shield_slam' + added 'dawn' from API -> total 2 abilities
        Assert.Equal(2, warrior.Abilities.Count);
        Assert.Contains(warrior.Abilities, a => a.Id == "dawn");
    }

    [Fact]
    public void RemoteEntityAdapter_TranslatesMona_ToMageDomainEntity()
    {
        // Arrange
        var remoteDto = new RemoteCharacterDto
        {
            name = "Mona",
            weapon = "Catalyst",
            vision = "Hydro",
            rarity = 5
        };

        // Act
        Character mage = RemoteEntityAdapter.ToDomainCharacter(remoteDto);

        // Assert
        Assert.IsType<Mage>(mage);
        Assert.Equal("Mona", mage.Name);
    }

    [Fact]
    public void BuildCharacterDossierText_GeneratesCompositeTextDocument()
    {
        // Arrange
        var charDto = new RemoteCharacterDto
        {
            name = "Zhongli",
            title = "Vago Mundo",
            vision = "Geo",
            weapon = "Polearm",
            nation = "Liyue",
            rarity = 5,
            skillTalents = new List<RemoteSkillDto>
            {
                new() { name = "Dominus Lapidis", description = "Creates Stone Stele" }
            }
        };

        var weaponDto = new RemoteWeaponDto
        {
            name = "Staff of Homa",
            type = "Polearm",
            rarity = 5,
            baseAttack = 46,
            subStat = "HP +20%"
        };

        // Act
        RootText doc = RemoteEntityAdapter.BuildCharacterDossierText(charDto, weaponDto);
        string renderedText = doc.Render();

        // Assert
        Assert.NotNull(doc);
        Assert.Contains("Досьє персонажа: Zhongli", renderedText);
        Assert.Contains("Dominus Lapidis", renderedText);
        Assert.Contains("Staff of Homa", renderedText);
    }
}
