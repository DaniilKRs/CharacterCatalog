using CharacterCatalog.Cli;
using CharacterCatalog.Core;
namespace CharacterCatalog.Strategies;

// Категорія: інфраструктурні дії.
public class InfrastructureStrategy : ICommandStrategy
{
    private readonly ICharacterRepository _repo;
    public InfrastructureStrategy(ICharacterRepository repo) => _repo = repo;

    public IEnumerable<Command> GetCommands(Cli.Cli cli)
    {
        yield return new Command("refresh", "Оновити список персонажів із джерела",
            CommandCategory.Infrastructure, _ =>
        {
            CliGraphic.Progress("Завантаження");
            _repo.Refresh();
            CliGraphic.Info($"Завантажено персонажів: {_repo.GetAll().Count}");
        });

        yield return new Command("save", "Зберегти дані у файл",
            CommandCategory.Infrastructure, _ =>
        {
            _repo.Save();
            CliGraphic.Info("Збережено у characters.json");
        });
    }
}
