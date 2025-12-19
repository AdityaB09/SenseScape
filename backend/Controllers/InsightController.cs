using Microsoft.AspNetCore.Mvc;
using SenseScape.Api.Models;
using SenseScape.Api.Services;

namespace SenseScape.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InsightController : ControllerBase
{
    private readonly DriftAnalyzer _drift;

    public InsightController(DriftAnalyzer drift)
    {
        _drift = drift;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var driftPoints = _drift.ComputeDrift();
        var now = DateTime.UtcNow;

        var messages = new List<InsightMessage>();

        if (driftPoints.Any())
        {
            var latestBucket = driftPoints.OrderByDescending(d => d.Bucket).First().Bucket;
            var latest = driftPoints.Where(d => d.Bucket == latestBucket).ToList();

            if (latest.Any())
            {
                var maxTension = latest.Max(d => d.Tension);
                if (maxTension > 0.7)
                {
                    messages.Add(new InsightMessage
                    {
                        Type = "tension",
                        GeneratedAt = now,
                        Message = $"Tension is rising in bucket {latestBucket}. " +
                                  $"Narratives show strong disagreement and mixed stances."
                    });
                }
                else
                {
                    messages.Add(new InsightMessage
                    {
                        Type = "consensus",
                        GeneratedAt = now,
                        Message = $"Narratives in {latestBucket} show moderate alignment. " +
                                  "Disagreement exists but is not dominant."
                    });
                }
            }
        }
        else
        {
            messages.Add(new InsightMessage
            {
                Type = "empty",
                GeneratedAt = now,
                Message = "No data yet. Ingest some experiences to see the SenseScape come alive."
            });
        }

        return Ok(messages);
    }
}
