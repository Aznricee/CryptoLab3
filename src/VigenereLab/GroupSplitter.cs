using System.Text;

namespace VigenereLab;

public static class GroupSplitter
{
    public static string[] Split(string text, int m)
    {
        var builders = Enumerable.Range(0, m).Select(_ => new StringBuilder()).ToArray();
        for (int i = 0; i < text.Length; i++)
        {
            builders[i % m].Append(text[i]);
        }
        return builders.Select(b => b.ToString()).ToArray();
    }
}
