namespace BarryAssistant.Application.Intents;

/// <summary>Shared keyword matching helpers (single home for logic previously copied per recognizer).</summary>
internal static class TextMatching
{
    public static bool ContainsAny(string text, IEnumerable<string>? words) =>
        words is not null && words.Any(w => !string.IsNullOrWhiteSpace(w) && text.Contains(w, StringComparison.Ordinal));

    public static bool StartsWithAny(string text, IEnumerable<string>? words) =>
        words is not null && words.Any(w => !string.IsNullOrWhiteSpace(w) && text.StartsWith(w, StringComparison.Ordinal));
}
