using Core.Game;
using Infra.Data;
using Infra.WebApi;
using CLI.Rendering;
using CLI.Strategies;

namespace CLI;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var renderer = new ConsoleRenderer();
        renderer.RenderHeader("Практичне заняття 14: Бізнес-логіка додатку та покроковий бій");

        var game = new Game(m => renderer.RenderMessage(m));
        var repo = new JsonGameRepository();
        var apiClient = new GenshinApiClient();

        // Створюємо початкових героїв
        game.RegisterCharacter(new Warrior("conan", "Конан", 130, 8, 20));
        game.RegisterCharacter(new Mage("ryze", "Райз", 90, 5, 14));

        // Ініціалізація фасаду CLI та реєстрація стратегій команд
        var cli = new CliFacade(renderer);
        cli.UseStrategy(new InfoCommandStrategy(game));
        cli.UseStrategy(new ActionCommandStrategy(game));
        cli.UseStrategy(new InfraCommandStrategy(game, repo, apiClient));

        renderer.RenderMessage("CLI Facade успішно налаштований трьома стратегіями команд.");
        renderer.RenderMessage("Введіть 'help' для переліку дій або 'exit' для завершення.\n");

        bool running = true;
        while (running)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("rpg-cli> ");
            Console.ResetColor();

            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (line.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                running = false;
                renderer.RenderMessage("Роботу CLI завершено.");
                break;
            }

            cli.ExecCommand(line);
        }
    }
}