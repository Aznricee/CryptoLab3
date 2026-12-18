namespace VigenereLab;

public sealed record LabResult(
    string Key,
    PreparedText Prepared,
    string Processed,
    int ExpectedLength,
    bool Trimmed,
    string Cipher,
    KasiskiResult Kasiski,
    GroupStats[] Groups,
    MicResult[] Mic,
    double[] LanguageMicZeroShift,
    KeyRecoveryResult Recovery,
    string RecoveredKey,
    bool DecryptionMatches)
{
    public int M => Key.Length;
    public bool LengthOk => Processed.Length == ExpectedLength;
}

public static class LabPipeline
{
    public static LabResult Run(string rawText, string rawKey, bool trim)
    {
        string key = TextPreparer.PrepareKey(rawKey);
        int m = key.Length;
        int expected = 600 * m;

        var prepared = TextPreparer.Prepare(rawText);
        string processed = prepared.Text;
        bool trimmed = false;
        if (trim && processed.Length > expected)
        {
            processed = TextPreparer.TrimToLength(processed, expected);
            trimmed = true;
        }

        string cipher = VigenereCipher.Encrypt(processed, key);
        var kasiski = KasiskiAnalyzer.Analyze(cipher, m);

        var groups = GroupSplitter.Split(cipher, m)
            .Select((g, i) => CoincidenceIndex.Analyze(i + 1, g))
            .ToArray();

        var mic = groups.Skip(1)
            .Select(g => MutualIndexAnalyzer.Analyze(groups[0], g))
            .ToArray();

        var plainGroups = GroupSplitter.Split(processed, m)
            .Select((g, i) => CoincidenceIndex.Analyze(i + 1, g))
            .ToArray();
        var languageMic = plainGroups.Skip(1)
            .Select(g => MutualIndexAnalyzer.Compute(plainGroups[0].Frequencies, plainGroups[0].Length, g.Frequencies, g.Length, 0))
            .ToArray();

        var shifts = new[] { 0 }.Concat(mic.Select(x => x.BestShift)).ToArray();
        var recovery = KeyRecovery.Recover(shifts, key);
        string recoveredKey = recovery.RealKeyRow?.Key ?? string.Empty;
        bool matches = recoveredKey.Length > 0 && VigenereCipher.Decrypt(cipher, recoveredKey) == processed;

        return new LabResult(
            key, prepared, processed, expected, trimmed, cipher, kasiski,
            groups, mic, languageMic, recovery, recoveredKey, matches);
    }
}
