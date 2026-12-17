using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Application.Intents;

/// <summary>Keyword-based recognizer. No network calls; also the fallback when an LLM call fails.</summary>
public sealed class RuleBasedIntentRecognizer : IIntentRecognizer
{
    private readonly IScenarioRepository _scenarios;
    private readonly ClarificationService _clarification;

    public RuleBasedIntentRecognizer(IScenarioRepository scenarios, ClarificationService clarification)
    {
        _scenarios = scenarios;
        _clarification = clarification;
    }

    public Task<string> RecognizeAsync(string userSpeech, CancellationToken cancellationToken = default) =>
        Task.FromResult(Recognize(userSpeech));

    public string Recognize(string userSpeech)
    {
        if (string.IsNullOrWhiteSpace(userSpeech))
        {
            return IntentLabels.Unclear;
        }

        var text = userSpeech.Trim().ToLowerInvariant();
        var intents = _scenarios.Scenario.Intents;

        if (intents.TryGetValue(IntentLabels.Yes, out var yes) && TextMatching.StartsWithAny(text, yes.Keywords))
        {
            return IntentLabels.Yes;
        }

        if (intents.TryGetValue(IntentLabels.No, out var no) && TextMatching.ContainsAny(text, no.Keywords))
        {
            return IntentLabels.No;
        }

        if (intents.TryGetValue(IntentLabels.SomethingElse, out var other) && TextMatching.ContainsAny(text, other.Keywords))
        {
            return IntentLabels.SomethingElse;
        }

        if (intents.TryGetValue(IntentLabels.CantFindTicket, out var ticket))
        {
            var mentionsTicket = TextMatching.ContainsAny(text, ticket.Keywords);
            var expressesProblem = TextMatching.ContainsAny(text, ticket.ProblemWords);
            var explicitMatch = TextMatching.ContainsAny(text, ticket.ExplicitPhrases);

            if (mentionsTicket && (expressesProblem || explicitMatch))
            {
                return IntentLabels.CantFindTicket;
            }
        }

        if (intents.TryGetValue(IntentLabels.ReceiptQuery, out var receipt))
        {
            var mentionsReceipt = TextMatching.ContainsAny(text, receipt.Keywords);
            var hasQueryWord = TextMatching.ContainsAny(text, receipt.ProblemWords);

            if (mentionsReceipt && hasQueryWord)
            {
                return IntentLabels.ReceiptQuery;
            }
        }

        return _clarification.TryGetClarificationIntent(text) ?? IntentLabels.Unclear;
    }
}
