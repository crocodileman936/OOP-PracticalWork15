using Core.Game;
using Core.Game.Patterns.Behavioral;
using Moq;
using Xunit;

namespace UnitTests.CoreTests;

/// <summary>
/// Verifies behavioral design patterns: Memento, Strategy, Observer, Command.
/// </summary>
public class BehavioralPatternsTests
{
    [Fact]
    public void Strategy_AggressiveAttack_DealsBonusDamage()
    {
        // Arrange
        var warrior = new Warrior("w1", "Berserker", health: 120, armor: 0, attack: 20);
        var target = new Warrior("t1", "Target", health: 100, armor: 0, attack: 10);
        IAttackStrategy aggroStrategy = new AggressiveAttackStrategy();

        // Act
        int calculatedDmg = aggroStrategy.CalculateDamage(warrior, target);

        // Assert - 20 attack * 1.3 = 26 damage
        Assert.Equal(26, calculatedDmg);
    }

    [Fact]
    public void Memento_SaveAndRestore_RestoresCharacterHealthState()
    {
        // Arrange
        var hero = new Warrior("h1", "Knight", health: 100, armor: 5, attack: 15);
        var caretaker = new GameHistoryCaretaker();

        // Act - Save state with 100 HP
        caretaker.SaveSnapshot(hero);

        // Hero takes damage
        hero.TakeDamage(40);
        Assert.True(hero.CurrentHealth < 100);

        // Restore snapshot
        var snapshot = caretaker.PopSnapshot();
        Assert.NotNull(snapshot);
        hero.SetState(snapshot.Health, snapshot.Resource);

        // Assert
        Assert.Equal(100, hero.CurrentHealth);
    }

    [Fact]
    public void Observer_BattleEventNotifier_NotifiesSubscribedObservers()
    {
        // Arrange
        var notifier = new BattleEventNotifier();
        var mockObserver = new Mock<IBattleObserver>();
        notifier.Subscribe(mockObserver.Object);

        // Act
        notifier.Notify("ATTACK", "Conan", "Ryze", 30);

        // Assert
        mockObserver.Verify(o => o.OnCombatEvent("ATTACK", "Conan", "Ryze", 30), Times.Once);
    }

    [Fact]
    public void Command_ExecuteAndUndo_RevertsDamageApplied()
    {
        // Arrange
        var attacker = new Warrior("a1", "Attacker", health: 100, armor: 0, attack: 25);
        var target = new Warrior("t1", "Defender", health: 100, armor: 5, attack: 10);
        var cmdManager = new BattleCommandManager();
        var attackCmd = new AttackBattleCommand(attacker, target, new StandardAttackStrategy());

        // Act - Execute attack (25 - 5 = 20 damage taken, HP drops to 80)
        cmdManager.ExecuteCommand(attackCmd);
        Assert.Equal(80, target.CurrentHealth);

        // Act - Undo attack (heals 20 damage back)
        bool undoSuccess = cmdManager.UndoLast();

        // Assert
        Assert.True(undoSuccess);
        Assert.Equal(100, target.CurrentHealth);
    }
}