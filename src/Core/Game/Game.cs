using Core.Game.Combat;

namespace Core.Game;

public class Game
{
    private readonly List<Character> _participants = new();
    private readonly List<Item> _itemCatalog = new();
    private readonly List<Ability> _abilityCatalog = new();
    private readonly TurnHistoryManager _history = new();
    private int _turnNumber;
    private Action<string>? _logAction;

    public IReadOnlyList<Character> Participants => _participants.AsReadOnly();
    public IReadOnlyList<Item> ItemCatalog => _itemCatalog.AsReadOnly();
    public IReadOnlyList<Ability> AbilityCatalog => _abilityCatalog.AsReadOnly();
    public TurnHistoryManager HistoryManager => _history;
    public int TurnNumber => _turnNumber;
    public bool IsGameOver => _participants.Count(c => c.IsAlive) <= 1;

    public Game(Action<string>? logAction = null)
    {
        _logAction = logAction;
        _turnNumber = 0;
    }

    public void SetLogger(Action<string> logAction) => _logAction = logAction;

    public void RegisterCharacter(Character character)
    {
        if (character != null && !_participants.Any(c => c.Id == character.Id))
        {
            _participants.Add(character);
            _logAction?.Invoke($"[GAME] Registered character: {character.Name} (ID: {character.Id}, Speed: {character.Speed})");
        }
    }

    public void RegisterItem(Item item)
    {
        if (item != null && !_itemCatalog.Any(i => i.Id == item.Id))
        {
            _itemCatalog.Add(item);
        }
    }

    public void RegisterAbility(Ability ability)
    {
        if (ability != null && !_abilityCatalog.Any(a => a.Id == ability.Id))
        {
            _abilityCatalog.Add(ability);
        }
    }

    public Character? FindCharacter(string idOrName)
    {
        return _participants.FirstOrDefault(c => 
            c.Id.Equals(idOrName, StringComparison.OrdinalIgnoreCase) || 
            c.Name.Equals(idOrName, StringComparison.OrdinalIgnoreCase));
    }

    public Item? FindItem(string idOrName)
    {
        return _itemCatalog.FirstOrDefault(i => 
            i.Id.Equals(idOrName, StringComparison.OrdinalIgnoreCase) || 
            i.Name.Equals(idOrName, StringComparison.OrdinalIgnoreCase));
    }

    public Ability? FindAbility(string idOrName)
    {
        return _abilityCatalog.FirstOrDefault(a => 
            a.Id.Equals(idOrName, StringComparison.OrdinalIgnoreCase) || 
            a.Name.Equals(idOrName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Черга ходів: сортування учасників за швидкістю (Speed)
    /// </summary>
    public List<Character> GetTurnOrder()
    {
        return _participants.Where(c => c.IsAlive)
                            .OrderByDescending(c => c.Speed)
                            .ToList();
    }

    public void StartTurn()
    {
        _turnNumber++;
        _logAction?.Invoke($"\n========== TURN #{_turnNumber} ==========");
        var order = GetTurnOrder();
        _logAction?.Invoke("Черга ходів: " + string.Join(" -> ", order.Select(c => $"{c.Name} (Spd {c.Speed})")));
    }

    public void SetTurn(int turn) => _turnNumber = turn;

    public int Attack(Character attacker, Character target)
    {
        int dmg = attacker.Attack(target, _logAction);
        _history.RecordAction(_turnNumber, attacker, target, "ATTACK", dmg, $"{attacker.Name} завдав {dmg} фізичної шкоди {target.Name}");
        return dmg;
    }

    public void Defend(Character character)
    {
        character.Defend(_logAction);
        _history.RecordAction(_turnNumber, character, character, "DEFEND", 0, $"{character.Name} зайняв захисну стійку");
    }

    public void Heal(Character character, int amount)
    {
        character.Heal(amount, _logAction);
        _history.RecordAction(_turnNumber, character, character, "HEAL", -amount, $"{character.Name} відновив {amount} HP");
    }

    public bool UseAbility(Character user, string abilityId, Character target)
    {
        bool success = user.ExecuteAbility(abilityId, target, _logAction);
        if (success)
        {
            _history.RecordAction(_turnNumber, user, target, $"ABILITY_{abilityId}", 0, $"{user.Name} використав навичку {abilityId} на {target.Name}");
        }
        return success;
    }

    public void EquipCharacter(Character character, Item item) => character.EquipItem(item, _logAction);

    public void ClearAll()
    {
        _participants.Clear();
        _itemCatalog.Clear();
        _abilityCatalog.Clear();
        _history.Clear();
        _turnNumber = 0;
    }
}