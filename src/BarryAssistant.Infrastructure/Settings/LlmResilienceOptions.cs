namespace BarryAssistant.Infrastructure.Settings;

/// <summary>Timeout and retry policy applied to every LLM call.</summary>
public sealed class LlmResilienceOptions
{
    public const string SectionName = "Llm";

    public int TimeoutSeconds { get; set; } = 15;
    public int MaxRetries { get; set; }
    public int RetryDelayMilliseconds { get; set; } = 500;
}
