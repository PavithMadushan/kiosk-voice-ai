using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Intents;
using Microsoft.Extensions.Logging;

namespace BarryAssistant.Application.Intents;

/// <summary>
/// Classifies intent with an LLM. The model output is validated against the known labels and
/// any LLM failure falls back to the rule-based recognizer.
/// </summary>
public sealed class LlmIntentRecognizer : IIntentRecognizer
{
    private readonly ILlmClient _llm;
    private readonly IScenarioRepository _scenarios;
    private readonly IIntentPromptBuilder _promptBuilder;
    private readonly ClarificationService _clarification;
    private readonly RuleBasedIntentRecognizer _fallback;
    private readonly LlmIntentSettings _settings;
    private readonly ILogger<LlmIntentRecognizer> _logger;

    public LlmIntentRecognizer(
        ILlmClient llm,
        IScenarioRepository scenarios,
        IIntentPromptBuilder promptBuilder,
        ClarificationService clarification,
        RuleBasedIntentRecognizer fallback,
        LlmIntentSettings settings,
        ILogger<LlmIntentRecognizer> logger)
    {
        _llm = llm;
        _scenarios = scenarios;
        _promptBuilder = promptBuilder;
        _clarification = clarification;
        _fallback = fallback;
        _settings = settings;
        _logger = logger;
    }

    public async Task<string> RecognizeAsync(string userSpeech, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userSpeech))
        {
            return IntentLabels.Unclear;
        }

        if (_settings.UseClarificationPrecheck)
        {
            var clarify = _clarification.TryGetClarificationIntent(userSpeech);
            if (!string.IsNullOrEmpty(clarify))
            {
                return clarify;
            }
        }

        var intents = _scenarios.Scenario.Intents;

        try
        {
            var prompt = _promptBuilder.Build(intents, _settings.IncludeExamplesInPrompt);
            var raw = await _llm.CompleteAsync(new LlmRequest(prompt, userSpeech), cancellationToken);
            return ToLabel(raw, intents.Keys);
        }
        catch (LlmException ex)
        {
            _logger.LogError(ex, "LLM intent recognition failed; falling back to local rules.");
            return _fallback.Recognize(userSpeech);
        }
    }

    // The model sometimes wraps the label ("Intent: CantFindTicket"), so match by containment first.
    private static string ToLabel(string? raw, IEnumerable<string> knownKeys)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return IntentLabels.Unclear;
        }

        var text = raw.Trim();

        foreach (var key in knownKeys)
        {
            if (text.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                return key;
            }
        }

        return IntentLabels.TryNormalize(text, out var label) ? label : IntentLabels.Unclear;
    }
}
