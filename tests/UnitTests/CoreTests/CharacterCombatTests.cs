using Core.Game;
using Xunit;

namespace UnitTests.CoreTests;

public class CharacterCombatTests
{
    [Fact]
    public void Warrior_TakeDamage_AppliesArmorReductionCorrectly()
    {
        // Arrange
        var warrior = new Warrior("w1", "Thorin", health: 100, armor: 10, attack: 15);
        int incomingRawDamage = 25;

        // Act
        int taken = warrior.TakeDamage(incomingRawDamage);

        // Assert: 25 raw damage - 10 armor = 15 taken damage. Health should be 85.
        Assert.Equal(15, taken);
        Assert.Equal(85, warrior.CurrentHealth);
    }

    [Fact]
    public void Character_CurrentHealth_NeverDropsBelowZero()
    {
        // Arrange
        var mage = new Mage("m1", "Gandalf", health: 50, armor: 2, attack: 10);
        int overkillDamage = 999;

        // Act
        mage.TakeDamage(overkillDamage);

        // Assert
        Assert.Equal(0, mage.CurrentHealth);
        Assert.False(mage.IsAlive);
    }

    [Fact]
    public void Character_Heal_DoesNotExceedMaxHealth()
    {
        // Arrange
        var warrior = new Warrior("w2", "Gimli", health: 100, armor: 5, attack: 12);
        warrior.TakeDamage(30); // HP drops to 75

        // Act
        warrior.Heal(50); // Overheal attempt

        // Assert
        Assert.Equal(100, warrior.CurrentHealth);
    }

    [Fact]
    public void Warrior_Defend_BoostsArmorOnNextHit_AndResetsAfter()
    {
        // Arrange
        var warrior = new Warrior("w3", "Ares", health: 100, armor: 10, attack: 15);
        // Base armor = 10. Defending armor = (10 * 1.5) + 5 = 20.
        warrior.Defend();

        // Act - hit 1 (with defense active)
        int taken1 = warrior.TakeDamage(30); // 30 - 20 = 10 taken

        // Act - hit 2 (defense should have reset)
        int taken2 = warrior.TakeDamage(30); // 30 - 10 = 20 taken

        // Assert
        Assert.Equal(10, taken1);
        Assert.Equal(20, taken2);
        Assert.False(warrior.IsDefending);
    }

    [Fact]
    public void Warrior_ExecuteAbility_DeductsRageAndDealsDamage()
    {
        // Arrange
        var warrior = new Warrior("w4", "Conan", health: 120, armor: 8, attack: 20);
        var dummy = new Warrior("target", "Target", health: 100, armor: 0, attack: 5);
        int initialRage = warrior.Rage; // 35 by default
        int abilityCost = 20;

        // Act
        bool success = warrior.ExecuteAbility("shield_slam", dummy);

        // Assert
        Assert.True(success);
        Assert.Equal(initialRage - abilityCost, warrior.Rage);
        Assert.True(dummy.CurrentHealth < 100);
    }
}