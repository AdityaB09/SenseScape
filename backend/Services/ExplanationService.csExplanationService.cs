using SenseScape.Api.Models;
using System.Net.Http.Json;

namespace SenseScape.Api.Services;

public class ExplanationService
{
    private readonly IHttpClientFactory _httpFactory;

    public ExplanationService(IHttpClientFactory? httpFactory = null)
    {
        _httpFactory = httpFactory ?? new HttpClientFactoryFallback();
    }

    public async Task EnrichClustersAsync(List<NarrativeCluster> clusters)
    {
        // Fallback: local templating, no network
        foreach (var c in clusters)
        {
            var emotionText = c.DominantEmotion switch
            {
                EmotionLabel.Joy => "optimistic and opportunity-focused",
                EmotionLabel.Anger => "frustrated and confrontational",
                EmotionLabel.Fear => "worried and risk-averse",
                EmotionLabel.Sadness => "disappointed and loss-oriented",
                _ => "mixed and ambiguous"
            };

            c.Title = $"Narrative {c.Id + 1}: {emotionText}";
            c.Summary = $"This narrative groups {c.DocumentCount} voices that feel {emotionText}. " +
                        $"They cluster tightly in semantic space, suggesting a coherent storyline.";
            c.Fears = "They fear losing control, being ignored, or facing negative outcomes.";
            c.Opposes = "They push back against perceived threats, unfairness, or instability.";
            c.ConfidenceLabel = c.DocumentCount > 15 ? "High" : "Moderate";

            // NOTE: if you want true Gen-AI: plug OpenAI here using OPENAI_API_KEY env,
            // build a prompt with cluster documents, and override Title/Summary/Fears/Opposes.
        }

        await Task.CompletedTask;
    }

    // tiny internal fallback to satisfy IHttpClientFactory usage
    private class HttpClientFactoryFallback : IHttpClientFactory
    {
        public HttpClient CreateClient(string name = "") => new();
    }
}
