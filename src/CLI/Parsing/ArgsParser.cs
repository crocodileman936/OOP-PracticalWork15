namespace CLI.Parsing;

public class ParsedArgs
{
    public string CommandName { get; }
    public List<string> Arguments { get; } = new();
    public Dictionary<string, string> Options { get; } = new(StringComparer.OrdinalIgnoreCase);

    public ParsedArgs(string commandName)
    {
        CommandName = commandName;
    }

    public bool HasOption(string name) => Options.ContainsKey(name);

    public string? GetOption(string name)
    {
        Options.TryGetValue(name, out var val);
        return val;
    }
}

public class ArgsParser
{
    public ParsedArgs Parse(string rawLine)
    {
        var tokens = Tokenize(rawLine);
        if (tokens.Count == 0) return new ParsedArgs(string.Empty);

        var result = new ParsedArgs(tokens[0]);

        for (int i = 1; i < tokens.Count; i++)
        {
            string t = tokens[i];
            if (t.StartsWith("--"))
            {
                string key = t.Substring(2);
                if (i + 1 < tokens.Count && !tokens[i + 1].StartsWith("--"))
                {
                    result.Options[key] = tokens[i + 1];
                    i++;
                }
                else
                {
                    result.Options[key] = "true";
                }
            }
            else
            {
                result.Arguments.Add(t);
            }
        }

        return result;
    }

    private List<string> Tokenize(string text)
    {
        var list = new List<string>();
        bool inQuotes = false;
        var sb = new System.Text.StringBuilder();

        foreach (char c in text)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (sb.Length > 0)
                {
                    list.Add(sb.ToString());
                    sb.Clear();
                }
            }
            else
            {
                sb.Append(c);
            }
        }

        if (sb.Length > 0) list.Add(sb.ToString());
        return list;
    }
}