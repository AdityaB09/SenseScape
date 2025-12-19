namespace SenseScape.Api.Models;

public class InsightMessage
{
    public string Type { get; set; } = ""; // e.g. "tension", "consensus"
    public string Message { get; set; } = "";
    public DateTime GeneratedAt { get; set; }
}
