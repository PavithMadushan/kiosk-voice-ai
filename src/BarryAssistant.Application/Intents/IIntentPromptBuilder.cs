using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Application.Intents;

/// <summary>Builds the classification prompt sent to an LLM.</summary>
public interface IIntentPromptBuilder
{
    string Build(IReadOnlyDictionary<string, IntentPattern> intents, bool includeExamples);
}
