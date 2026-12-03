using Core.Game;
using Infra.Display;
using Moq;
using Xunit;

namespace UnitTests.InfraTests;

public class MockDisplayerTests
{
    [Fact]
    public void Game_AttackAction_InvokesDisplayerMessages()
    {
        // Arrange
        var mockDisplayer = new Mock<IDisplayer>();
        var game = new Game(msg => mockDisplayer.Object.DisplayMessage(msg));

        var attacker = new Warrior("a1", "Attacker", health: 100, armor: 0, attack: 25);
        var target = new Mage("t1", "Target", health: 80, armor: 0, attack: 10);
        game.RegisterCharacter(attacker);
        game.RegisterCharacter(target);

        // Act
        game.Attack(attacker, target);

        // Assert - Verify using Moq that DisplayMessage was called with attack logging info
        mockDisplayer.Verify(d => d.DisplayMessage(It.Is<string>(s => s.Contains("[ATTACK]"))), Times.Once);
        mockDisplayer.Verify(d => d.DisplayMessage(It.Is<string>(s => s.Contains("Target takes"))), Times.Once);
    }

    [Fact]
    public void CharacterDto_MapsDomainCharacter_ToDisplayableTextCorrectly()
    {
        // Arrange
        var warrior = new Warrior("hero_1", "Conan", health: 120, armor: 10, attack: 20);
        var axe = new Item("axe_titan", "Titan Axe", bonusAttack: 15);
        warrior.EquipItem(axe);

        // Act
        var dto = new CharacterDto(warrior);
        string output = dto.ToDisplayText();

        // Assert
        Assert.Contains("[hero_1] Conan (Warrior)", output);
        Assert.Contains("Attack: 35", output); // 20 base + 15 axe
        Assert.Contains("Titan Axe", output);
    }

    [Fact]
    public void MockDisplayer_Display_AcceptsIDisplayableContract()
    {
        // Arrange
        var mockDisplayer = new Mock<IDisplayer>();
        var dummyDisplayable = new Mock<IDisplayable>();
        dummyDisplayable.Setup(d => d.ToDisplayText()).Returns("Custom Display Output");

        // Act
        mockDisplayer.Object.Display(dummyDisplayable.Object);

        // Assert
        mockDisplayer.Verify(d => d.Display(It.Is<IDisplayable>(x => x.ToDisplayText() == "Custom Display Output")), Times.Once);
    }
}