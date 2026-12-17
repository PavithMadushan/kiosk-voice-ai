namespace BarryAssistant.Infrastructure.Settings;

public enum IntentProvider
{
    RuleBased,
    AzureOpenAI,
    Groq,
}

/// <summary>Chooses which recognizer classifies the user's intent.</summary>
public sealed class IntentOptions
{
    public const string SectionName = "Intent";

    public IntentProvider Provider { get; set; } = IntentProvider.RuleBased;
}
