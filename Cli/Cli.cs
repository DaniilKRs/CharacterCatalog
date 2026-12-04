using CharacterCatalog.Core;
namespace CharacterCatalog.Cli;

// Фасад консольного інтерфейсу.
public class Cli
{
    private readonly Dictionary<string, Command> _commands = new();
    private readonly ArgsParser _parser = new();
    private readonly IRenderer _renderer;
    public bool IsRunning { get; private set; }

    public Cli(IRenderer renderer) => _renderer = renderer;

    // Реєструє команди зі стратегії.
    public void UseStrategy(ICommandStrategy strategy)
    {
        foreach (var cmd in strategy.GetCommands(this))
            _commands[cmd.Name] = cmd;
    }

    // Виконує сирий рядок вводу.
    public void ExecCommand(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return;
        var args = _parser.Parse(raw);

        if (args.CommandName == "help") { ShowHelp(); return; }
        if (args.CommandName == "exit") { IsRunning = false; return; }

        if (!_commands.TryGetValue(args.CommandName, out var cmd))
        {
            CliGraphic.Error($"Невідома команда '{args.CommandName}'. Введіть help.");
            return;
        }

        try { cmd.Execute(args); }
        catch (Exception ex) { CliGraphic.Error($"Помилка: {ex.Message}"); }
    }

    // Використовується іншими класами для виводу.
    public void Display(IRenderable renderable) => renderable.Render(_renderer);

    // Діалоговий ввід.
    public string Prompt(string question)
    {
        Console.Write($"{question}: ");
        return Console.ReadLine() ?? "";
    }

    public void Run()
    {
        IsRunning = true;
        CliGraphic.Info("Каталог персонажів. help - список команд, exit - вихід.");
        while (IsRunning)
        {
            Console.Write("> ");
            var line = Console.ReadLine();
            if (line == null) break;
            ExecCommand(line);
        }
    }

    private void ShowHelp()
    {
        foreach (var group in _commands.Values.GroupBy(c => c.Category))
        {
            Console.WriteLine($"[{group.Key}]");
            foreach (var c in group) Console.WriteLine($"  {c.Name,-10} {c.Description}");
        }
        Console.WriteLine("[System]\n  help       Список команд\n  exit       Вихід");
    }
}
