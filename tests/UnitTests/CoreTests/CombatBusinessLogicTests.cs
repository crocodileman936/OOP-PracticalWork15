using Core.Game;
using Core.Game.Combat;
using Xunit;

namespace UnitTests.CoreTests;

public class CombatBusinessLogicTests
{
    [Fact]
    public void CombatCalculator_PhysicalDamage_AppliesArmorAndResistCorrectly()
    {
        // Arrange: Warrior (atk 30), Target (armor 10, physRes 0.20 = 20%)
        var attacker = new Warrior("att", "Attacker", health: 100, armor: 0, attack: 30);
        var target = new Warrior("tgt", "Target", health: 100, armor: 10, attack: 10);
        target.PhysicalResist = 0.20;

        // Formula: max(0, 30 - 10) * (1 - 0.20) = 20 * 0.8 = 16 damage
        int calculatedDmg = CombatCalculator.CalculatePhysicalDamage(attacker, target);

        // Assert
        Assert.Equal(16, calculatedDmg);
    }

    [Fact]
    public void CombatCalculator_MagicDamage_AppliesFormulaFromSpecification()
    {
        // Arrange
        var mage = new Mage("mage1", "Archmage", health: 80, armor: 0, attack: 20);
        var target = new Warrior("war1", "Target", health: 120, armor: 10, attack: 10);
        var ability = new Ability("fireball", "Fireball", power: 40, cost: 20, "Burn");

        // Mage settings
        mage.ResPen = 0.10;
        target.MagicResist = 0.30; // Net res factor = 1 - 0.30 + 0.10 = 0.80
        mage.ActiveBuffs.Add(5);   // bonus_flat = 5
        mage.ProficiencyBonus = 1.0;

        // dmg_flat = 40 + (20 * 0.5) = 50
        // res_factor = 0.80
        // bonus_flat = 5
        // (50 * 0.80 + 5) * 1.0 = (40 + 5) * 1.0 = 45 magic damage
        int calculated = CombatCalculator.CalculateMagicDamage(mage, target, ability);

        // Assert
        Assert.Equal(45, calculated);
    }

    [Fact]
    public void Game_GetTurnOrder_SortsBySpeedDescending()
    {
        // Arrange: Fast Mage (speed 110), Slow Warrior (speed 95)
        var game = new Game();
        var slowWarrior = new Warrior("w1", "Slow Warrior", health: 100, armor: 5, attack: 10, speed: 95);
        var fastMage = new Mage("m1", "Fast Mage", health: 80, armor: 2, attack: 15, speed: 110);

        game.RegisterCharacter(slowWarrior);
        game.RegisterCharacter(fastMage);

        // Act
        var order = game.GetTurnOrder();

        // Assert
        Assert.Equal(2, order.Count);
        Assert.Equal("m1", order[0].Id); // Fast mage acts first
        Assert.Equal("w1", order[1].Id); // Slow warrior acts second
    }

    [Fact]
    public void Game_AttackAction_RecordsInTurnHistory()
    {
        // Arrange
        var game = new Game();
        var attacker = new Warrior("a1", "Attacker", health: 100, armor: 0, attack: 25);
        var target = new Warrior("t1", "Target", health: 100, armor: 0, attack: 10);
        target.PhysicalResist = 0.0;
        game.RegisterCharacter(attacker);
        game.RegisterCharacter(target);
        game.StartTurn();

        // Act
        game.Attack(attacker, target);

        // Assert
        Assert.Single(game.HistoryManager.History);
        var record = game.HistoryManager.History[0];
        Assert.Equal(1, record.TurnNumber);
        Assert.Equal("a1", record.ActorId);
        Assert.Equal("t1", record.TargetId);
        Assert.Equal("ATTACK", record.ActionType);
        Assert.True(record.DamageDealt > 0);
    }
}