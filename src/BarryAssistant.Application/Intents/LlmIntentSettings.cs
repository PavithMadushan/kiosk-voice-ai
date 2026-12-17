namespace BarryAssistant.Application.Intents;

/// <summary>Per-provider behaviour switches for <see cref="LlmIntentRecognizer"/>.</summary>
public sealed record LlmIntentSettings(bool IncludeExamplesInPrompt, bool UseClarificationPrecheck);
