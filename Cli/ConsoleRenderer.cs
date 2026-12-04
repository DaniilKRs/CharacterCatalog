using CharacterCatalog.Core;
namespace CharacterCatalog.Cli;

public class ConsoleRenderer : IRenderer
{
    public void Title(string text)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"== {text} ==");
        Console.ResetColor();
    }
    public void Field(string name, string value) => Console.WriteLine($"  {name,-10}: {value}");
    public void Link(string label, string url)
    {
        Console.Write($"  {label,-10}: ");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(url);
        Console.ResetColor();
    }
    public void Separator() => Console.WriteLine(new string('-', 40));
}
