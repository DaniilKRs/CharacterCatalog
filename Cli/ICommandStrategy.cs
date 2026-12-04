namespace CharacterCatalog.Cli;

public interface ICommandStrategy
{
    // Стратегія отримує фасад, щоб команди могли виводити дані й ставити запитання.
    IEnumerable<Command> GetCommands(Cli cli);
}
