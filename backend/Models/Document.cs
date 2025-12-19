namespace SenseScape.Api.Models;

public enum EmotionLabel
{
    Neutral,
    Joy,
    Anger,
    Fear,
    Sadness
}

public enum StanceLabel
{
    Neutral,
    Support,
    Oppose,
    Uncertain
}

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Source { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime Timestamp { get; set; }

    public EmotionLabel Emotion { get; set; }
    public StanceLabel Stance { get; set; }
    public string Framing { get; set; } = "";
    public double Certainty { get; set; }

    public double[] Embedding { get; set; } = Array.Empty<double>();
    public int ClusterId { get; set; } = -1;
}

public class IngestRequest
{
    public string Source { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime? Timestamp { get; set; }
}
