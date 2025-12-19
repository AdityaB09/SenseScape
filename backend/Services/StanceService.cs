using SenseScape.Api.Models;

namespace SenseScape.Api.Services;

public class StanceService
{
    private readonly string[] supportWords = { "support","agree","approve","back","endorse","good","should" };
    private readonly string[] opposeWords = { "oppose","disagree","reject","bad","shouldnt","shouldn't" };

    public StanceLabel Classify(string[] tokens)
    {
        int sup = tokens.Count(t => supportWords.Contains(t));
        int opp = tokens.Count(t => opposeWords.Contains(t));

        if (sup == 0 && opp == 0) return StanceLabel.Neutral;
        if (sup > opp) return StanceLabel.Support;
        if (opp > sup) return StanceLabel.Oppose;
        return StanceLabel.Uncertain;
    }

    public string GuessFraming(string text)
    {
        if (text.Contains("cost", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("price", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("fund", StringComparison.OrdinalIgnoreCase))
            return "Economic";

        if (text.Contains("ethical", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("rights", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("justice", StringComparison.OrdinalIgnoreCase))
            return "Moral / Ethical";

        if (text.Contains("performance", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("accuracy", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("model", StringComparison.OrdinalIgnoreCase))
            return "Technical";

        return "General / Social";
    }
}
