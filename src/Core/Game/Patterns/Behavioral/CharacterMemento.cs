namespace Core.Game.Patterns.Behavioral;

/// <summary>
/// Memento Pattern: Stores internal character state snapshot preserving encapsulation.
/// </summary>
public record CharacterMemento(
    string CharacterId,
    int Health,
    int Resource,
    bool IsDefending,
    DateTime CreatedAt
);

public class GameHistoryCaretaker
{
    private readonly Stack<CharacterMemento> _mementoStack = new();

    public void SaveSnapshot(Character character)
    {
        var memento = new CharacterMemento(
            character.Id,
            character.CurrentHealth,
            character.GetResource(),
            character.IsDefending,
            DateTime.Now
        );
        _mementoStack.Push(memento);
    }

    public bool CanRestore => _mementoStack.Count > 0;

    public CharacterMemento? PopSnapshot()
    {
        return _mementoStack.Count > 0 ? _mementoStack.Pop() : null;
    }
}