namespace Core.Game.Patterns.Behavioral;

/// <summary>
/// Observer Pattern: Notifies subscribers about combat and health events without tight coupling.
/// </summary>
public interface IBattleObserver
{
    void OnCombatEvent(string eventType, string sourceName, string targetName, int value);
}

public class BattleEventNotifier
{
    private readonly List<IBattleObserver> _observers = new();

    public void Subscribe(IBattleObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IBattleObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string eventType, string sourceName, string targetName, int value)
    {
        foreach (var observer in _observers)
        {
            observer.OnCombatEvent(eventType, sourceName, targetName, value);
        }
    }
}