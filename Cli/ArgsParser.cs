using System.Text;
namespace CharacterCatalog.Cli;

// create --name "Ім'я Прізвище" --level 5  ->  Args
public class ArgsParser
{
    public Args Parse(string raw)
    {
        var tokens = Tokenize(raw);
        var args = new Args { CommandName = tokens.Count > 0 ? tokens[0].ToLowerInvariant() : "" };

        for (int i = 1; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (t.StartsWith("--") && t.Length > 2)
            {
                var key = t[2..];
                // опція зі значенням або прапорець
                if (i + 1 < tokens.Count && !tokens[i + 1].StartsWith("--"))
                    args.Options[key] = tokens[++i];
                else
                    args.Options[key] = "true";
            }
            else args.Positional.Add(t);
        }
        return args;
    }

    private static List<string> Tokenize(string raw)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        bool inQuotes = false;
        foreach (var ch in raw)
        {
            if (ch == '"') inQuotes = !inQuotes;
            else if (char.IsWhiteSpace(ch) && !inQuotes)
            {
                if (sb.Length > 0) { result.Add(sb.ToString()); sb.Clear(); }
            }
            else sb.Append(ch);
        }
        if (sb.Length > 0) result.Add(sb.ToString());
        return result;
    }
}
