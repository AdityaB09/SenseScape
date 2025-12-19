using SenseScape.Api.Models;

namespace SenseScape.Api.Services;

public class EmotionService
{
    private readonly HashSet<string> joy = new(new[] { "love","excited","happy","amazing","great","awesome" });
    private readonly HashSet<string> anger = new(new[] { "angry","hate","furious","outrage","annoyed" });
    private readonly HashSet<string> fear = new(new[] { "afraid","scared","terrified","worry","worried","anxious" });
    private readonly HashSet<string> sadness = new(new[] { "sad","depressed","upset","disappointed","tragic" });

    public EmotionLabel Classify(string[] tokens)
    {
        int j = 0, a = 0, f = 0, s = 0;
        foreach (var t in tokens)
        {
            if (joy.Contains(t)) j++;
            else if (anger.Contains(t)) a++;
            else if (fear.Contains(t)) f++;
            else if (sadness.Contains(t)) s++;
        }

        var max = new[] { (EmotionLabel.Joy, j), (EmotionLabel.Anger, a),
                          (EmotionLabel.Fear, f), (EmotionLabel.Sadness, s) }
                  .OrderByDescending(x => x.Item2)
                  .First();

        return max.Item2 == 0 ? EmotionLabel.Neutral : max.Item1;
    }
}
