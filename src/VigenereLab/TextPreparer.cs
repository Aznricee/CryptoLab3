using System.Text;

namespace VigenereLab;

public sealed record PreparedText(
    string Text,
    IReadOnlyDictionary<char, int> RemovedSymbols,
    IReadOnlyDictionary<char, int> RemovedLetters,
    int ApostrophesNormalized);

public static class TextPreparer
{
    private const string ApostropheVariants = "'’ʼ";

    public static PreparedText Prepare(string raw)
    {
        var sb = new StringBuilder(raw.Length);
        var removed = new SortedDictionary<char, int>();
        var removedLetters = new SortedDictionary<char, int>();
        int normalized = 0;

        foreach (char original in raw)
        {
            char c = char.ToLowerInvariant(original);
            if (ApostropheVariants.Contains(c))
            {
                if (c != '\'')
                {
                    normalized++;
                }
                sb.Append('\'');
            }
            else if (char.IsWhiteSpace(c) || c == '_')
            {
                if (sb.Length > 0 && sb[^1] != '_')
                {
                    sb.Append('_');
                }
            }
            else if (Alphabet.Contains(c))
            {
                sb.Append(c);
            }
            else
            {
                Increment(removed, original);
                if (char.IsLetter(original))
                {
                    Increment(removedLetters, original);
                }
            }
        }

        while (sb.Length > 0 && sb[^1] == '_')
        {
            sb.Length--;
        }

        return new PreparedText(sb.ToString(), removed, removedLetters, normalized);
    }

    public static string PrepareKey(string rawKey)
    {
        string key = new string(rawKey.Trim().ToLowerInvariant()
            .Select(c => ApostropheVariants.Contains(c) ? '\'' : c)
            .ToArray());

        if (key.Length is < 3 or > 5)
        {
            throw new ArgumentException($"Довжина ключа має бути від 3 до 5 символів, зараз {key.Length} («{key}»).");
        }

        foreach (char c in key)
        {
            if (!Alphabet.Contains(c))
            {
                throw new ArgumentException($"Символ ключа '{c}' не належить алфавіту.");
            }
        }

        return key;
    }

    public static string TrimToLength(string text, int length) =>
        text.Length > length ? text[..length] : text;

    private static void Increment(IDictionary<char, int> map, char c) =>
        map[c] = map.TryGetValue(c, out int n) ? n + 1 : 1;
}
