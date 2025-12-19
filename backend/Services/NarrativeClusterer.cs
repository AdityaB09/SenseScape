using SenseScape.Api.Models;

namespace SenseScape.Api.Services;

public class NarrativeClusterer
{
    private readonly InMemoryStore _store;

    public NarrativeClusterer(InMemoryStore store)
    {
        _store = store;
    }

    public List<NarrativeCluster> ComputeClusters(int k = 6)
    {
        var docs = _store.GetDocuments().Where(d => d.Embedding.Length > 0).ToList();
        if (!docs.Any()) return new();

        k = Math.Min(k, docs.Count);

        var rnd = new Random(42);
        var centroids = docs.OrderBy(_ => rnd.Next()).Take(k).Select(d => d.Embedding.ToArray()).ToArray();

        for (int iter = 0; iter < 10; iter++)
        {
            // Assign
            foreach (var d in docs)
            {
                int best = 0;
                double bestSim = double.NegativeInfinity;

                for (int i = 0; i < centroids.Length; i++)
                {
                    double sim = EmbeddingService.Cosine(d.Embedding, centroids[i]);
                    if (sim > bestSim)
                    {
                        bestSim = sim;
                        best = i;
                    }
                }

                d.ClusterId = best;
            }

            // Recompute centroids
            for (int i = 0; i < centroids.Length; i++)
            {
                var clusterDocs = docs.Where(d => d.ClusterId == i).ToList();
                if (!clusterDocs.Any()) continue;

                var dim = centroids[i].Length;
                var newCentroid = new double[dim];

                foreach (var d in clusterDocs)
                {
                    for (int j = 0; j < dim; j++)
                        newCentroid[j] += d.Embedding[j];
                }

                for (int j = 0; j < dim; j++)
                    newCentroid[j] /= clusterDocs.Count;

                centroids[i] = newCentroid;
            }
        }

        // Build cluster summaries
        var clusters = new List<NarrativeCluster>();
        for (int i = 0; i < centroids.Length; i++)
        {
            var clusterDocs = docs.Where(d => d.ClusterId == i).ToList();
            if (!clusterDocs.Any()) continue;

            var emotion = clusterDocs
                .GroupBy(d => d.Emotion)
                .OrderByDescending(g => g.Count())
                .First().Key;

            double tension = clusterDocs
                .Select(d => (double)d.Stance)
                .GroupBy(v => v)
                .Select(g => g.Count())
                .DefaultIfEmpty(0)
                .Average();

            clusters.Add(new NarrativeCluster
            {
                Id = i,
                Centroid = centroids[i],
                DocumentCount = clusterDocs.Count,
                DominantEmotion = emotion,
                TensionScore = tension
            });
        }

        return clusters;
    }
}
