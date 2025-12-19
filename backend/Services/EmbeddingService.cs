namespace SenseScape.Api.Services;

public class EmbeddingService
{
    private const int Dim = 64;

    public double[] EmbedTokens(string[] tokens)
    {
        var vec = new double[Dim];
        if (tokens.Length == 0) return vec;

        foreach (var token in tokens)
        {
            int hash = token.GetHashCode();
            int idx = Math.Abs(hash % Dim);
            vec[idx] += 1.0;
        }

        // L2 normalise
        double norm = Math.Sqrt(vec.Sum(v => v * v));
        if (norm > 0)
        {
            for (int i = 0; i < Dim; i++)
                vec[i] /= norm;
        }

        return vec;
    }

    public static double Cosine(double[] a, double[] b)
    {
        double dot = 0;
        double na = 0;
        double nb = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }
        if (na == 0 || nb == 0) return 0;
        return dot / (Math.Sqrt(na) * Math.Sqrt(nb));
    }
}
