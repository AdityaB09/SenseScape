using SenseScape.Api.Models;

namespace SenseScape.Api.Services;

public class InMemoryStore
{
    private readonly List<Document> _docs = new();
    private readonly object _lock = new();

    public IReadOnlyList<Document> GetDocuments()
    {
        lock (_lock)
        {
            return _docs.ToList();
        }
    }

    public void Add(Document doc)
    {
        lock (_lock)
        {
            _docs.Add(doc);
        }
    }
}
