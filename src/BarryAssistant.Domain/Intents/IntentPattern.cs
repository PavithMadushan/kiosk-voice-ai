namespace BarryAssistant.Domain.Intents;

/// <summary>Keyword and example data describing a single intent (loaded from the scenario script).</summary>
public sealed class IntentPattern
{
    public string Description { get; set; } = string.Empty;
    public string[] Examples { get; set; } = Array.Empty<string>();

    /// <summary>Words that on their own signal the intent (used for Yes / No / SomethingElse).</summary>
    public string[] MustContainAny { get; set; } = Array.Empty<string>();

    /// <summary>Legacy alias of <see cref="MustContainAny"/> used by older scripts.</summary>
    public string[] ContainsAny { get; set; } = Array.Empty<string>();

    public string[] ProblemWords { get; set; } = Array.Empty<string>();
    public string[] ExplicitPhrases { get; set; } = Array.Empty<string>();
    public bool IsIncludedInClarification { get; set; }

    /// <summary>All trigger keywords, whichever property the script used.</summary>
    public IEnumerable<string> Keywords => (MustContainAny ?? Array.Empty<string>()).Concat(ContainsAny ?? Array.Empty<string>());
}
