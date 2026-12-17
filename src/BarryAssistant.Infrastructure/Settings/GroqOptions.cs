namespace BarryAssistant.Infrastructure.Settings;

/// <summary>Groq settings. <see cref="ApiKey"/> is a secret.</summary>
public sealed class GroqOptions
{
    public const string SectionName = "Groq";

    public string ApiKey { get; set; } = string.Empty;
    public string ApiUrl { get; set; } = "https://api.groq.com/openai/v1/chat/completions";
    public string ModelName { get; set; } = "llama-3.3-70b-versatile";

    public double Temperature { get; set; }
    public int MaxTokens { get; set; } = 5;

    public bool IncludeExamplesInPrompt { get; set; }
    public bool UseClarificationPrecheck { get; set; }
}
