using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Application.Intents;

/// <summary>
/// Detects "almost matched" utterances (e.g. mentions a problem but not the ticket) so the
/// assistant can ask a clarifying question instead of guessing.
/// </summary>
public sealed class ClarificationService
{
    private readonly IScenarioRepository _scenarios;

    public ClarificationService(IScenarioRepository scenarios) => _scenarios = scenarios;

    /// <summary>Returns a 'Clarify…' label, or null when no clarification is needed.</summary>
    public string? TryGetClarificationIntent(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var lower = text.ToLowerInvariant();

        foreach (var (label, pattern) in _scenarios.Scenario.Intents)
        {
            if (!pattern.IsIncludedInClarification)
            {
                continue;
            }

            var hasProblemWord = TextMatching.ContainsAny(lower, pattern.ProblemWords);
            if (!hasProblemWord && label != IntentLabels.SomethingElse)
            {
                continue;
            }

            // The required token was said, so this is a normal intent, not a clarification.
            if (TextMatching.ContainsAny(lower, pattern.Keywords))
            {
                continue;
            }

            if (label == IntentLabels.SomethingElse && !lower.StartsWith("something", StringComparison.Ordinal) && !lower.Contains("else", StringComparison.Ordinal))
            {
                continue;
            }

            return IntentLabels.ClarifyPrefix + label;
        }

        return null;
    }
}
