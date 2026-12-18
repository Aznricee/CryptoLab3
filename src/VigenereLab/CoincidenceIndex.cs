namespace VigenereLab;

public sealed record GroupStats(int Number, string Text, int[] Frequencies, double Ic)
{
    public int Length => Text.Length;
}

public static class CoincidenceIndex
{
    public static int[] Frequencies(string text)
    {
        var f = new int[Alphabet.Size];
        foreach (char c in text)
        {
            f[Alphabet.IndexOf(c)]++;
        }
        return f;
    }

    public static double Compute(int[] frequencies, int length)
    {
        if (length < 2)
        {
            return 0;
        }
        double numerator = frequencies.Sum(f => (double)f * (f - 1));
        return numerator / ((double)length * (length - 1));
    }

    public static GroupStats Analyze(int number, string text)
    {
        var f = Frequencies(text);
        return new GroupStats(number, text, f, Compute(f, text.Length));
    }
}
