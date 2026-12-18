namespace VigenereLab;

public sealed record KasiskiCandidate(
    string Fragment,
    IReadOnlyList<int> Positions,
    IReadOnlyList<int> Distances,
    int Gcd);

public sealed record KasiskiResult(
    IReadOnlyList<KasiskiCandidate> Candidates,
    KasiskiCandidate? Chosen,
    int ExpectedPeriod)
{
    public int? FoundPeriod => Chosen?.Gcd;
}

public static class KasiskiAnalyzer
{
    public static KasiskiResult Analyze(string cipher, int expectedPeriod, int minLength = 3, int minOccurrences = 4)
    {
        var candidates = new List<KasiskiCandidate>();

        for (int len = minLength; len <= cipher.Length / minOccurrences; len++)
        {
            var map = new Dictionary<string, List<int>>();
            for (int i = 0; i + len <= cipher.Length; i++)
            {
                string fragment = cipher.Substring(i, len);
                if (!map.TryGetValue(fragment, out var list))
                {
                    list = new List<int>();
                    map[fragment] = list;
                }
                list.Add(i);
            }

            var repeated = map.Where(p => p.Value.Count >= minOccurrences).ToList();
            if (repeated.Count == 0)
            {
                break;
            }

            foreach (var (fragment, positions) in repeated)
            {
                var distances = new List<int>();
                for (int i = 1; i < positions.Count; i++)
                {
                    distances.Add(positions[i] - positions[i - 1]);
                }
                int gcd = distances.Aggregate(0, Gcd);
                candidates.Add(new KasiskiCandidate(fragment, positions, distances, gcd));
            }
        }

        var maximal = candidates
            .Where(c => !candidates.Any(d =>
                d.Fragment.Length > c.Fragment.Length &&
                d.Positions.Count == c.Positions.Count &&
                d.Fragment.Contains(c.Fragment)))
            .ToList();

        var ordered = maximal
            .OrderByDescending(c => c.Gcd == expectedPeriod)
            .ThenByDescending(c => c.Gcd > 0 && c.Gcd % expectedPeriod == 0)
            .ThenByDescending(c => c.Fragment.Length)
            .ThenByDescending(c => c.Positions.Count)
            .ThenBy(c => c.Positions[0])
            .ToList();

        var chosen = ordered.FirstOrDefault(c => c.Gcd == expectedPeriod);
        return new KasiskiResult(ordered, chosen, expectedPeriod);
    }

    public static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }
}
