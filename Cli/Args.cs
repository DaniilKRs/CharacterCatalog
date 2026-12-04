namespace CharacterCatalog.Cli;

// Об'єктне представлення розпарсених аргументів.
public class Args
{
    public string CommandName { get; init; } = "";
    public List<string> Positional { get; } = new();
    public Dictionary<string, string> Options { get; } = new();

    public string? Pos(int i) => i < Positional.Count ? Positional[i] : null;
    public string? Opt(string name) => Options.TryGetValue(name, out var v) ? v : null;
    public bool Has(string name) => Options.ContainsKey(name);
}
