namespace CharacterCatalog.Cli;

public enum CommandCategory { Display, Transformative, Infrastructure }

// Інкапсулює логіку команди замість "голої" лямбди.
public class Command
{
    private readonly Action<Args> _handler;

    public string Name { get; }
    public string Description { get; }
    public CommandCategory Category { get; }

    public Command(string name, string description, CommandCategory category, Action<Args> handler)
    {
        Name = name; Description = description; Category = category; _handler = handler;
    }

    public void Execute(Args args) => _handler(args);
}
