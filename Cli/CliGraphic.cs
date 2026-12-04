namespace CharacterCatalog.Cli;

// Консольно-специфічні елементи оформлення.
public static class CliGraphic
{
    public static void Info(string msg)    => Colored(msg, ConsoleColor.Green);
    public static void Warning(string msg) => Colored(msg, ConsoleColor.Yellow);
    public static void Error(string msg)   => Colored(msg, ConsoleColor.Red);

    public static void Table(string[] headers, IEnumerable<string[]> rows)
    {
        var all = rows.ToList();
        var widths = headers.Select((h, i) =>
            Math.Max(h.Length, all.Count == 0 ? 0 : all.Max(r => r[i].Length))).ToArray();

        string Line(string[] cells) =>
            "| " + string.Join(" | ", cells.Select((c, i) => c.PadRight(widths[i]))) + " |";

        Console.WriteLine(Line(headers));
        Console.WriteLine("|-" + string.Join("-|-", widths.Select(w => new string('-', w))) + "-|");
        foreach (var r in all) Console.WriteLine(Line(r));
    }

    public static void Progress(string label, int steps = 20, int delayMs = 30)
    {
        Console.Write($"{label} [");
        for (int i = 0; i < steps; i++) { Console.Write("#"); Thread.Sleep(delayMs); }
        Console.WriteLine("] готово");
    }

    private static void Colored(string msg, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(msg);
        Console.ResetColor();
    }
}
