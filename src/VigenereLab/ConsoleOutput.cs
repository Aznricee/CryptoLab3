using System.Globalization;

namespace VigenereLab;

public static class ConsoleOutput
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Print(LabResult r)
    {
        PrintPreparation(r);
        PrintKasiski(r);
        PrintFrequencies(r);
        PrintMic(r);
        PrintKeyRecovery(r);
    }

    private static void PrintPreparation(LabResult r)
    {
        Header("Підготовка тексту");
        Console.WriteLine($"Ключ: {r.Key} (m = {r.M})");
        Console.WriteLine($"Довжина після очищення: {r.Prepared.Text.Length}, потрібно 600·m = {r.ExpectedLength}");

        Console.WriteLine(r.Prepared.RemovedSymbols.Count == 0
            ? "Видалених символів немає."
            : "Видалені символи: " + string.Join(" ", r.Prepared.RemovedSymbols.Select(p => $"[{Show(p.Key)}]×{p.Value}")));
        if (r.Prepared.RemovedLetters.Count > 0)
        {
            Warn("Видалено літери поза алфавітом: " + string.Join(" ", r.Prepared.RemovedLetters.Select(p => $"{p.Key}×{p.Value}")));
        }
        if (r.Prepared.ApostrophesNormalized > 0)
        {
            Console.WriteLine($"Апострофів ’/ʼ зведено до ': {r.Prepared.ApostrophesNormalized}");
        }
    }

    private static void PrintKasiski(LabResult r)
    {
        var k = r.Kasiski;
        Header("Тест Казіскі (позиції з 1, d — відстані між сусідніми входженнями)");
        if (k.Chosen is { } c)
        {
            Console.WriteLine($"Підрядок: {c.Fragment}");
            Console.WriteLine($"Позиції: {string.Join(", ", c.Positions.Select(p => p + 1))}");
            Console.WriteLine(string.Join(", ", c.Distances.Select((d, i) => $"d{i + 1} = {d}")));
            Console.WriteLine($"M = НСД = {c.Gcd} = m");
        }
        else
        {
            Warn($"Підрядка з НСД = m = {r.M} не знайдено.");
        }

        Console.WriteLine();
        Console.WriteLine($"Усі кандидати ({k.Candidates.Count}):");
        Row("Підрядок", "Входжень", "Позиції", "Відстані", "НСД", "НСД = m");
        foreach (var x in k.Candidates)
        {
            Row(x.Fragment,
                x.Positions.Count.ToString(),
                string.Join(", ", x.Positions.Select(p => p + 1)),
                string.Join(", ", x.Distances),
                x.Gcd.ToString(),
                x.Gcd == r.M ? "так" : "ні");
        }
    }

    private static void PrintFrequencies(LabResult r)
    {
        Header("Частоти символів у групах та IC");
        Row(new[] { "Символ" }.Concat(r.Groups.Select(g => $"Група {g.Number}")).ToArray());
        for (int i = 0; i < Alphabet.Size; i++)
        {
            Row(new[] { Alphabet.Letters[i].ToString() }.Concat(r.Groups.Select(g => g.Frequencies[i].ToString())).ToArray());
        }
        Row(new[] { "p" }.Concat(r.Groups.Select(g => g.Length.ToString())).ToArray());
        Row(new[] { "IC" }.Concat(r.Groups.Select(g => Num(g.Ic))).ToArray());
    }

    private static void PrintMic(LabResult r)
    {
        Header("Взаємний індекс співпадіння MIC(1, q)");
        Row(new[] { "s" }.Concat(r.Mic.Select(x => $"MIC(1,{x.Q})")).ToArray());
        for (int s = 0; s < Alphabet.Size; s++)
        {
            Row(new[] { s.ToString() }.Concat(r.Mic.Select(x => Num(x.Values[s]) + (x.BestShift == s ? " *" : ""))).ToArray());
        }
        Console.WriteLine();
        foreach (var x in r.Mic)
        {
            Console.WriteLine($"s_{x.Q} = {x.BestShift}, MIC max = {Num(x.BestValue)}");
        }
        Console.WriteLine();
        Console.WriteLine("MIC при s = 0 між групами відкритого тексту (значення для української мови):");
        for (int i = 0; i < r.LanguageMicZeroShift.Length; i++)
        {
            Console.WriteLine($"  (1,{i + 2}): {Num(r.LanguageMicZeroShift[i])}");
        }
    }

    private static void PrintKeyRecovery(LabResult r)
    {
        var rec = r.Recovery;
        Header("Алфавіти груп, зсунуті на s_q, та кандидати ключа");
        Row(rec.Shifts.Select((s, i) => i == 0 ? "Група 1" : $"Група {i + 1} (s={s})")
            .Concat(new[] { "Ключ", "" }).ToArray());
        foreach (var row in rec.Rows)
        {
            Row(row.Key.Select(c => c.ToString())
                .Concat(new[] { row.Key, row.MatchesRealKey ? "<- реальний ключ" : "" }).ToArray());
        }
        Console.WriteLine();
        if (rec.RealKeyRow is { } real)
        {
            Console.WriteLine($"Відновлений ключ: {r.RecoveredKey} (рядок {real.Row + 1})");
            Console.WriteLine($"Розшифрування збігається з відкритим текстом: {(r.DecryptionMatches ? "так" : "ні")}");
        }
        else
        {
            Warn("Реального ключа серед кандидатів немає: зсуви s_q визначено з помилкою.");
        }
    }

    private static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }

    private static void Row(params string[] cells) => Console.WriteLine(string.Join("\t", cells));

    private static void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static string Num(double value) => value.ToString("0.000000", Inv);

    private static string Show(char c) => char.IsWhiteSpace(c) || char.IsControl(c) ? $"U+{(int)c:X4}" : c.ToString();
}
