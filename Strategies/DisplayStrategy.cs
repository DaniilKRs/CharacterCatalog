using CharacterCatalog.Cli;
using CharacterCatalog.Core;
namespace CharacterCatalog.Strategies;

// Категорія: вивід інформації.
public class DisplayStrategy : ICommandStrategy
{
    private readonly ICharacterRepository _repo;
    public DisplayStrategy(ICharacterRepository repo) => _repo = repo;

    public IEnumerable<Command> GetCommands(Cli.Cli cli)
    {
        yield return new Command("list", "Список усіх персонажів", CommandCategory.Display, _ =>
        {
            CliGraphic.Table(new[] { "Id", "Ім'я", "Раса", "Рівень" },
                _repo.GetAll().Select(c => new[] { c.Id.ToString(), c.Name, c.Race, c.Level.ToString() }));
        });

        yield return new Command("info", "info <id> - детальна інформація", CommandCategory.Display, a =>
        {
            if (!int.TryParse(a.Pos(0), out var id)) { CliGraphic.Warning("Використання: info <id>"); return; }
            var c = _repo.GetById(id);
            if (c == null) { CliGraphic.Warning("Персонажа не знайдено."); return; }
            cli.Display(c);
        });
    }
}
