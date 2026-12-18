using System.Text;
using VigenereLab;

Console.OutputEncoding = Encoding.UTF8;

bool trim = args.Contains("--trim");
string? root = FindRoot(Directory.GetCurrentDirectory()) ?? FindRoot(AppContext.BaseDirectory);
if (root is null)
{
    Console.Error.WriteLine("Не знайдено папку input з файлами plain.txt і key.txt.");
    return 1;
}

string outputDir = Path.Combine(root, "output");
var utf8 = new UTF8Encoding(false);

try
{
    string raw = File.ReadAllText(Path.Combine(root, "input", "plain.txt"), Encoding.UTF8);
    string key = File.ReadAllText(Path.Combine(root, "input", "key.txt"), Encoding.UTF8);
    var result = LabPipeline.Run(raw, key, trim);

    Directory.CreateDirectory(outputDir);
    File.WriteAllText(Path.Combine(outputDir, "processed.txt"), result.Processed, utf8);
    File.WriteAllText(Path.Combine(outputDir, "cipher.txt"), result.Cipher, utf8);
    File.WriteAllLines(Path.Combine(outputDir, "groups.txt"),
        result.Groups.SelectMany(g => new[] { $"Група {g.Number} ({g.Length} символів):", g.Text, "" }), utf8);

    ConsoleOutput.Print(result);
    Console.WriteLine();
    Console.WriteLine($"Тексти збережено в {outputDir}: processed.txt, cipher.txt, groups.txt");
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Помилка: {ex.Message}");
    return 1;
}

static string? FindRoot(string start)
{
    for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
    {
        if (File.Exists(Path.Combine(dir.FullName, "input", "plain.txt")))
        {
            return dir.FullName;
        }
    }
    return null;
}
