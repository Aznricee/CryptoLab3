namespace VigenereLab;

public sealed record MicResult(int Q, double[] Values, int BestShift)
{
    public double BestValue => Values[BestShift];
}

public static class MutualIndexAnalyzer
{
    public static double Compute(int[] f1, int p1, int[] fq, int pq, int shift)
    {
        double sum = 0;
        for (int i = 0; i < Alphabet.Size; i++)
        {
            sum += (double)f1[i] * fq[Alphabet.Mod(i + shift)];
        }
        return sum / ((double)p1 * pq);
    }

    public static MicResult Analyze(GroupStats first, GroupStats other)
    {
        var values = new double[Alphabet.Size];
        int best = 0;
        for (int s = 0; s < Alphabet.Size; s++)
        {
            values[s] = Compute(first.Frequencies, first.Length, other.Frequencies, other.Length, s);
            if (values[s] > values[best])
            {
                best = s;
            }
        }
        return new MicResult(other.Number, values, best);
    }
}
