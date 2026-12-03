using Core.Game;
using CLI.Parsing;
using CLI.Rendering;

namespace CLI.Strategies;

public class InfoCommandStrategy : ICommandStrategy
{
    private readonly Game _game;
    public string CategoryName => "Інформаційні дії";

    public InfoCommandStrategy(Game game)
    {
        _game = game;
    }

    public bool CanHandle(string commandName)
    {
        return commandName.Equals("ls", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("stats", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("help", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("order", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("history", StringComparison.OrdinalIgnoreCase);
    }

    public void Execute(ParsedArgs args, CliFacade cli)
    {
        switch (args.CommandName.ToLower())
        {
            case "help":
                cli.DisplayMessage("\n=== СПИСОК ДОСТУПНИХ КОМАНД ===");
                foreach (var st in cli.GetStrategies())
                {
                    cli.DisplayMessage($"[{st.CategoryName}]");
                    foreach (var (cmd, desc) in st.GetCommandHelp())
                    {
                        cli.DisplayMessage($"  {cmd,-18} {desc}");
                    }
                }
                cli.DisplayMessage("");
                break;

            case "ls":
                string category = args.Arguments.Count > 0 ? args.Arguments[0].ToLower() : "char";
                if (category == "char")
                {
                    cli.DisplayMessage("=== СПИСОК ПЕРСОНАЖІВ ===");
                    foreach (var c in _game.Participants)
                    {
                        cli.DisplayMessage($"[{c.Id}] {c.Name} (HP {c.CurrentHealth}/{c.MaxHealth}, Armor {c.TotalArmor}, ATK {c.TotalAttack}, Speed {c.Speed}, Res {c.PhysicalResist*100}%/{c.MagicResist*100}%)");
                    }
                }
                else if (category == "item")
                {
                    cli.DisplayMessage("=== КАТАЛОГ ПРЕДМЕТІВ ===");
                    foreach (var i in _game.ItemCatalog) cli.DisplayMessage(i.ToString());
                }
                break;

            case "stats":
                string? targetId = args.Arguments.Count > 0 ? args.Arguments[0] : null;
                if (targetId == null)
                {
                    cli.DisplayMessage("Вкажіть ID персонажа: stats <id>");
                    return;
                }
                var hero = _game.FindCharacter(targetId);
                if (hero != null)
                {
                    cli.DisplayMessage($"Статистика персонажа {hero.Name}: HP={hero.CurrentHealth}/{hero.MaxHealth}, Броня={hero.TotalArmor}, Атака={hero.TotalAttack}, Швидкість={hero.Speed}, Фіз.Резист={hero.PhysicalResist*100}%, Маг.Резист={hero.MagicResist*100}%");
                }
                else
                {
                    cli.DisplayMessage("Персонажа не знайдено.");
                }
                break;

            case "order":
                var turnOrder = _game.GetTurnOrder();
                cli.DisplayMessage("=== ЧЕРГА ХОДІВ (ЗА ШВИДКІСТЮ SPEED) ===");
                for (int i = 0; i < turnOrder.Count; i++)
                {
                    cli.DisplayMessage($"  {i + 1}. {turnOrder[i].Name} (Швидкість: {turnOrder[i].Speed}, Стан: {(turnOrder[i].IsAlive ? "Живий" : "Полеглий")})");
                }
                break;

            case "history":
                cli.DisplayMessage("=== ЖУРНАЛ КРОКІВ ТА БОЙОВИХ ДІЙ ===");
                var records = _game.HistoryManager.History;
                if (records.Count == 0)
                {
                    cli.DisplayMessage("(Журнал порожній, бойових дій ще не було)");
                }
                else
                {
                    foreach (var r in records)
                    {
                        cli.DisplayMessage($"[Хід #{r.TurnNumber}] {r.ActionType}: {r.Description} [{r.Timestamp:HH:mm:ss}]");
                    }
                }
                break;
        }
    }

    public IEnumerable<(string Command, string Description)> GetCommandHelp()
    {
        yield return ("ls [char|item]", "Вивести перелік персонажів або предметів");
        yield return ("stats <id>", "Детальна статистика героя");
        yield return ("order", "Черга ходів учасників за швидкістю Speed");
        yield return ("history", "Журнал кроків та історії поєдинку");
        yield return ("help", "Довідка по командах");
    }
}