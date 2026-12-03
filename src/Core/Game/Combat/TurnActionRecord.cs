namespace Core.Game.Combat;

public record TurnActionRecord(
    int TurnNumber,
    string ActorId,
    string ActorName,
    string TargetId,
    string TargetName,
    string ActionType,
    int DamageDealt,
    string Description,
    DateTime Timestamp
);

public class TurnHistoryManager
{
    private readonly List<TurnActionRecord> _history = new();

    public IReadOnlyList<TurnActionRecord> History => _history.AsReadOnly();

    public void RecordAction(int turn, Character actor, Character target, string action, int damage, string desc)
    {
        _history.Add(new TurnActionRecord(
            turn,
            actor.Id,
            actor.Name,
            target.Id,
            target.Name,
            action,
            damage,
            desc,
            DateTime.Now
        ));
    }

    public void Clear() => _history.Clear();
}