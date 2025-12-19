using SenseScape.Api.Models;

namespace SenseScape.Api.Services;

public class DriftAnalyzer
{
    private readonly InMemoryStore _store;

    public DriftAnalyzer(InMemoryStore store)
    {
        _store = store;
    }

    public List<DriftPoint> ComputeDrift()
    {
        var docs = _store.GetDocuments().Where(d => d.ClusterId >= 0).ToList();
        if (!docs.Any()) return new();

        var buckets = docs.GroupBy(d => d.Timestamp.ToString("yyyy-MM-dd"));

        var result = new List<DriftPoint>();

        foreach (var bucket in buckets.OrderBy(g => g.Key))
        {
            var byCluster = bucket.GroupBy(d => d.ClusterId);
            foreach (var cluster in byCluster)
            {
                double stanceSpread = cluster.Select(d => (double)d.Stance).Distinct().Count();
                double tension = cluster.Select(d => d.Certainty).DefaultIfEmpty(0.5).Average();

                result.Add(new DriftPoint
                {
                    Bucket = bucket.Key,
                    ClusterId = cluster.Key,
                    Volume = cluster.Count(),
                    Spread = stanceSpread,
                    Tension = tension
                });
            }
        }

        return result;
    }
}
