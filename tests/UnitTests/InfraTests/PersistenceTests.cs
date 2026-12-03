using Core.Game;
using Core.Text;
using Infra.Data;
using Xunit;

namespace UnitTests.InfraTests;

public class PersistenceTests
{
    [Fact]
    public void JsonGameRepository_SaveAndLoad_PreservesGameStateAndStats()
    {
        // Arrange
        string testPath = Path.Combine(Path.GetTempPath(), $"test_game_{Guid.NewGuid()}.json");
        var repo = new JsonGameRepository();

        var originalGame = new Game();
        var hero = new Warrior("conan_test", "Conan The Barbarian", health: 150, armor: 12, attack: 22);
        var sword = new Item("sword_legend", "Legendary Sword", bonusAttack: 10);
        hero.EquipItem(sword);
        originalGame.RegisterCharacter(hero);
        originalGame.RegisterItem(sword);
        originalGame.StartTurn();

        try
        {
            // Act - Save
            repo.Save(originalGame, testPath);
            Assert.True(File.Exists(testPath));

            // Act - Load into fresh Game instance
            var loadedGame = new Game();
            repo.Load(loadedGame, testPath);

            // Assert
            Assert.Equal(originalGame.TurnNumber, loadedGame.TurnNumber);
            var loadedHero = loadedGame.FindCharacter("conan_test");
            Assert.NotNull(loadedHero);
            Assert.Equal("Conan The Barbarian", loadedHero.Name);
            Assert.Equal(32, loadedHero.TotalAttack); // 22 base + 10 sword
            Assert.Single(loadedHero.EquippedItems);
        }
        finally
        {
            if (File.Exists(testPath)) File.Delete(testPath);
        }
    }

    [Fact]
    public void JsonTextRepository_SaveAndLoad_PreservesDocumentTreeHierarchy()
    {
        // Arrange
        string testPath = Path.Combine(Path.GetTempPath(), $"test_doc_{Guid.NewGuid()}.json");
        var repo = new JsonTextRepository();

        var originalDoc = new RootText();
        var section = new HeaderText("OOP Design Principles", rank: 0, id: "sec_oop");
        section.Add(new ParagraphText("p_solid", "SOLID ensures maintainable systems."));
        section.Add(new LinkText("l_wiki", "Wikipedia", "https://wikipedia.org"));
        originalDoc.Add(section);

        try
        {
            // Act - Save
            repo.Save(originalDoc, testPath);
            Assert.True(File.Exists(testPath));

            // Act - Load
            RootText loadedDoc = repo.Load(testPath);

            // Assert
            Assert.Single(loadedDoc.Children);
            var loadedHeader = Assert.IsType<HeaderText>(loadedDoc.Children[0]);
            Assert.Equal("OOP Design Principles", loadedHeader.Title);
            Assert.Equal(2, loadedHeader.Children.Count);
        }
        finally
        {
            if (File.Exists(testPath)) File.Delete(testPath);
        }
    }
}