namespace SenseScape.Api.Services;

public class TextPreprocessor
{
    private static readonly HashSet<string> StopWords = new(new[]
    {
        "the","is","a","an","of","to","and","in","it","that","this","on","for","with","as","by"
    });

    public string[] Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        var tokens = text
            .ToLowerInvariant()
            .Split(new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !StopWords.Contains(t))
            .ToArray();

        return tokens;
    }
}
