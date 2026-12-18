namespace VigenereLab;

public static class Alphabet
{
    public const string Letters = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя_'";

    public static int Size => Letters.Length;

    public static bool Contains(char c) => Letters.Contains(c);

    public static int IndexOf(char c)
    {
        int index = Letters.IndexOf(c);
        if (index < 0)
        {
            throw new ArgumentException($"Символ '{c}' (U+{(int)c:X4}) не належить алфавіту.", nameof(c));
        }
        return index;
    }

    public static char At(int index) => Letters[Mod(index)];

    public static int Mod(int value) => ((value % Size) + Size) % Size;
}
