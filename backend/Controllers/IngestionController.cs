using Microsoft.AspNetCore.Mvc;
using SenseScape.Api.Models;
using SenseScape.Api.Services;

namespace SenseScape.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngestionController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly TextPreprocessor _pre;
    private readonly EmbeddingService _embed;
    private readonly EmotionService _emotion;
    private readonly StanceService _stance;

    public IngestionController(
        InMemoryStore store,
        TextPreprocessor pre,
        EmbeddingService embed,
        EmotionService emotion,
        StanceService stance)
    {
        _store = store;
        _pre = pre;
        _embed = embed;
        _emotion = emotion;
        _stance = stance;
    }

    [HttpPost]
    public IActionResult Ingest([FromBody] IngestRequest request)
    {
        var ts = request.Timestamp ?? DateTime.UtcNow;
        var tokens = _pre.Tokenize(request.Text);
        var emb = _embed.EmbedTokens(tokens);
        var emo = _emotion.Classify(tokens);
        var st = _stance.Classify(tokens);
        var framing = _stance.GuessFraming(request.Text);

        var doc = new Document
        {
            Source = request.Source,
            Text = request.Text,
            Timestamp = ts,
            Embedding = emb,
            Emotion = emo,
            Stance = st,
            Framing = framing,
            Certainty = tokens.Length > 30 ? 0.9 : 0.6
        };

        _store.Add(doc);
        return Ok(doc);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_store.GetDocuments());
    }

    [HttpPost("demo-seed")]
    public IActionResult SeedDemo()
    {
        var examples = new[]
        {
            new IngestRequest{
                Source="reddit",
                Text="I am excited about this new AI tool. It feels amazing, although I'm a bit worried about privacy.",
                Timestamp=DateTime.UtcNow.AddDays(-7)
            },
            new IngestRequest{
                Source="news",
                Text="Critics strongly oppose the policy, calling it unfair and harmful for small creators.",
                Timestamp=DateTime.UtcNow.AddDays(-5)
            },
            new IngestRequest{
                Source="yt-comments",
                Text="Honestly this update is great. Performance improved and I'm happy with the new features.",
                Timestamp=DateTime.UtcNow.AddDays(-3)
            },
            new IngestRequest{
                Source="forum",
                Text="This change terrifies me. I'm scared they'll remove the old UI and force everyone onto this.",
                Timestamp=DateTime.UtcNow.AddDays(-1)
            }
        };

        foreach (var e in examples)
        {
            Ingest(e);
        }

        return Ok(_store.GetDocuments());
    }
}
