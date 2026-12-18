namespace VigenereLab;

public sealed record KeyCandidateRow(int Row, string Key, bool MatchesRealKey);

public sealed record KeyRecoveryResult(
    IReadOnlyList<int> Shifts,
    IReadOnlyList<KeyCandidateRow> Rows,
    KeyCandidateRow? RealKeyRow);

public static class KeyRecovery
{
    public static KeyRecoveryResult Recover(IReadOnlyList<int> shifts, string realKey)
    {
        var rows = Enumerable.Range(0, Alphabet.Size)
            .Select(r =>
            {
                string key = new string(shifts.Select(s => Alphabet.At(r + s)).ToArray());
                return new KeyCandidateRow(r, key, key == realKey);
            })
            .ToList();

        return new KeyRecoveryResult(shifts, rows, rows.FirstOrDefault(x => x.MatchesRealKey));
    }
}
