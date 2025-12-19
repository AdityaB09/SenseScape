namespace SenseScape.Api.Models;

public class NarrativeCluster
{
    public int Id { get; set; }
    public double[] Centroid { get; set; } = Array.Empty<double>();
    public int DocumentCount { get; set; }
    public EmotionLabel DominantEmotion { get; set; }
    public double TensionScore { get; set; }

    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Fears { get; set; } = "";
    public string Opposes { get; set; } = "";
    public string ConfidenceLabel { get; set; } = "";
}
