using CharacterCatalog.Cli;
using CharacterCatalog.Core;
namespace CharacterCatalog.Strategies;

// Категорія: трансформативні дії.
public class TransformStrategy : ICommandStrategy
{
    private readonly ICharacterRepository _repo;
    public TransformStrategy(ICharacterRepository repo) => _repo = repo;

    public IEnumerable<Command> GetCommands(Cli.Cli cli)
    {
        yield return new Command("create",
            "Створити персонажа (діалог або --name --race --level --graphic)",
            CommandCategory.Transformative, a =>
        {
            var name  = a.Opt("name")    ?? cli.Prompt("Ім'я");
            var race  = a.Opt("race")    ?? cli.Prompt("Раса");
            var lvlS  = a.Opt("level")   ?? cli.Prompt("Рівень");
            var url   = a.Opt("graphic") ?? cli.Prompt("Посилання на графіку");

            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ім'я не може бути порожнім.");
            if (!int.TryParse(lvlS, out var lvl) || lvl < 1) throw new ArgumentException("Рівень має бути числом >= 1.");

            var c = _repo.Add(name, race, lvl, url);
            CliGraphic.Info("Створено:");
            cli.Display(c);
        });
    }
}
