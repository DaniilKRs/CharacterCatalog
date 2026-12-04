using CharacterCatalog.Cli;
using CharacterCatalog.Core;
using CharacterCatalog.Strategies;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

ICharacterRepository repo = new StubCharacterRepository();
var cli = new CharacterCatalog.Cli.Cli(new ConsoleRenderer());

cli.UseStrategy(new DisplayStrategy(repo));
cli.UseStrategy(new TransformStrategy(repo));
cli.UseStrategy(new InfrastructureStrategy(repo));

// Режим через аргументи: dotnet run -- info 1
if (args.Length > 0) cli.ExecCommand(string.Join(' ', args.Select(a => a.Contains(' ') ? $"\"{a}\"" : a)));
else cli.Run();
