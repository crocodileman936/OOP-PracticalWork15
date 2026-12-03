using Core.Game;
using Core.Game.Patterns.Behavioral;
using CLI.Parsing;

namespace CLI.Strategies;

public class ActionCommandStrategy : ICommandStrategy
{
    private readonly Game _game;
    private readonly BattleCommandManager _cmdManager = new();
    private IAttackStrategy _strategy = new StandardAttackStrategy();

    public string CategoryName => "Трансформативні дії";

    public ActionCommandStrategy(Game game)
    {
        _game = game;
    }

    public bool CanHandle(string commandName)
    {
        return commandName.Equals("act", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("strategy", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("undo", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("create", StringComparison.OrdinalIgnoreCase);
    }

    public void Execute(ParsedArgs args, CliFacade cli)
    {
        switch (args.CommandName.ToLower())
        {
            case "strategy":
                string s = args.Arguments.Count > 0 ? args.Arguments[0].ToLower() : "standard";
                _strategy = s switch
                {
                    "aggro" or "aggressive" => new AggressiveAttackStrategy(),
                    "def" or "defensive" => new DefensiveAttackStrategy(),
                    _ => new StandardAttackStrategy()
                };
                cli.DisplayMessage($"[ПАТЕРН STRATEGY] Активовано стратегію: {_strategy.StrategyName}");
                break;

            case "act":
                if (args.Arguments.Count < 3)
                {
                    cli.DisplayMessage("Формат: act <attack|heal> <actor> <target>");
                    return;
                }
                string action = args.Arguments[0].ToLower();
                var actor = _game.FindCharacter(args.Arguments[1]);
                var target = _game.FindCharacter(args.Arguments[2]);
                if (actor == null || target == null)
                {
                    cli.DisplayMessage("[ПОМИЛКА] Персонажа або ціль не знайдено.");
                    return;
                }

                int currentTurn = _game.TurnNumber == 0 ? 1 : _game.TurnNumber;

                if (action == "attack")
                {
                    int raw = _strategy.CalculateDamage(actor, target);
                    var cmd = new AttackBattleCommand(actor, target, _strategy, m => cli.DisplayMessage(m));
                    _cmdManager.ExecuteCommand(cmd);

                    _game.HistoryManager.RecordAction(
                        currentTurn,
                        actor,
                        target,
                        "ATTACK",
                        raw,
                        $"{actor.Name} атакував {target.Name} зі стратегією {_strategy.StrategyName}"
                    );
                }
                else if (action == "heal")
                {
                    actor.Heal(25, m => cli.DisplayMessage(m));
                    _game.HistoryManager.RecordAction(
                        currentTurn,
                        actor,
                        actor,
                        "HEAL",
                        -25,
                        $"{actor.Name} відновив 25 HP"
                    );
                }
                break;

            case "undo":
                if (_cmdManager.UndoLast())
                {
                    cli.DisplayMessage("[ПАТЕРН COMMAND UNDO] Останню бойову дію скасовано, здоров'я відновлено!");
                    _game.HistoryManager.RecordAction(
                        _game.TurnNumber == 0 ? 1 : _game.TurnNumber,
                        _game.Participants.FirstOrDefault() ?? new Warrior("sys", "System"),
                        _game.Participants.FirstOrDefault() ?? new Warrior("sys", "System"),
                        "UNDO",
                        0,
                        "Скасовано попередню дію (Undo)"
                    );
                }
                else
                {
                    cli.DisplayMessage("[ПАТЕРН COMMAND UNDO] Черга порожня, нема дій для скасування.");
                }
                break;

            case "create":
                cli.DisplayMessage("Діалог створення нового персонажа:");
                Console.Write("Введіть ID: ");
                string id = Console.ReadLine()?.Trim() ?? "hero";
                Console.Write("Введіть ім'я: ");
                string name = Console.ReadLine()?.Trim() ?? "Hero";
                Console.Write("Клас (warrior/mage) [warrior]: ");
                string cls = Console.ReadLine()?.Trim().ToLower() ?? "warrior";

                Character c = cls == "mage" ? new Mage(id, name) : new Warrior(id, name);
                _game.RegisterCharacter(c);
                cli.DisplayMessage($"[УСПІХ] Персонаж {c.Name} створений і доданий до поєдинку!");
                break;
        }
    }

    public IEnumerable<(string Command, string Description)> GetCommandHelp()
    {
        yield return ("strategy <standard|aggro|def>", "Змінити бойову стратегію розрахунку шкоди");
        yield return ("act attack <a1> <a2>", "Завдати удару за активною стратегією");
        yield return ("act heal <target>", "Відновити здоров'я персонажу");
        yield return ("undo", "Скасувати останній удар за патерном Command");
        yield return ("create", "Створити нового персонажа через діалог");
    }
}