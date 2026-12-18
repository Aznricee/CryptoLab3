namespace VigenereLab;

public static class VigenereCipher
{
    public static string Encrypt(string text, string key) => Transform(text, key, 1);

    public static string Decrypt(string text, string key) => Transform(text, key, -1);

    private static string Transform(string text, string key, int sign)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentException("Ключ не може бути порожнім.", nameof(key));
        }

        var result = new char[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            int p = Alphabet.IndexOf(text[i]);
            int k = Alphabet.IndexOf(key[i % key.Length]);
            result[i] = Alphabet.At(p + sign * k);
        }
        return new string(result);
    }
}
