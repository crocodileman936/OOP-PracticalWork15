using Core.Game;
using Infra.Data;
using Infra.WebApi;
using CLI.Parsing;

namespace CLI.Strategies;

public class InfraCommandStrategy : ICommandStrategy
{
    private readonly Game _game;
    private readonly IGameRepository _repo;
    private readonly IRemoteApiClient _apiClient;

    public string CategoryName => "Інфраструктурні дії";

    public InfraCommandStrategy(Game game, IGameRepository repo, IRemoteApiClient? apiClient = null)
    {
        _game = game;
        _repo = repo;
        _apiClient = apiClient ?? new GenshinApiClient();
    }

    public bool CanHandle(string commandName)
    {
        return commandName.Equals("save", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("load", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("fetch", StringComparison.OrdinalIgnoreCase) ||
               commandName.Equals("api-ls", StringComparison.OrdinalIgnoreCase);
    }

    public void Execute(ParsedArgs args, CliFacade cli)
    {
        switch (args.CommandName.ToLower())
        {
            case "save":
                string savePath = args.GetOption("file") ?? "data/game_state.json";
                _repo.Save(_game, savePath);
                cli.DisplayMessage($"[УСПІХ] Стан гри збережено: {savePath}");
                break;

            case "load":
                string loadPath = args.GetOption("file") ?? "data/game_state.json";
                _repo.Load(_game, loadPath);
                cli.DisplayMessage($"[УСПІХ] Стан гри завантажено: {loadPath}");
                break;

            case "api-ls":
                cli.DisplayMessage("Отримання каталогу героїв із Web API...");
                var list = _apiClient.GetCharacterNamesAsync().GetAwaiter().GetResult();
                cli.DisplayMessage($"Доступні у хмарі: {string.Join(", ", list)}");
                break;

            case "fetch":
                if (args.Arguments.Count == 0)
                {
                    cli.DisplayMessage("Формат: fetch <name> [--weapon <wpn>]");
                    return;
                }
                string name = args.Arguments[0];
                var dto = _apiClient.GetCharacterAsync(name).GetAwaiter().GetResult();
                if (dto != null)
                {
                    var hero = RemoteEntityAdapter.ToDomainCharacter(dto);
                    _game.RegisterCharacter(hero);
                    cli.DisplayMessage($"[УСПІХ] Персонажа {hero.Name} стягнуто з Web API та додано у гру!");
                }
                else
                {
                    cli.DisplayMessage("Персонажа не знайдено.");
                }
                break;
        }
    }

    public IEnumerable<(string Command, string Description)> GetCommandHelp()
    {
        yield return ("save [--file <шлях>]", "Зберегти стан гри у файл JSON");
        yield return ("load [--file <шлях>]", "Відновити стан гри з файлу JSON");
        yield return ("api-ls", "Переглянути список персонажів у хмарному Web API");
        yield return ("fetch <name>", "Завантажити персонажа з Web API та зареєструвати");
    }
}