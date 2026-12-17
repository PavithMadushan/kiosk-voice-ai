namespace BarryAssistant.Infrastructure.Settings;

/// <summary>Azure OpenAI settings. <see cref="ApiKey"/> is a secret.</summary>
public sealed class AzureOpenAiOptions
{
    public const string SectionName = "AzureOpenAI";

    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = string.Empty;
    public string ApiVersion { get; set; } = "2024-02-15-preview";

    public double Temperature { get; set; }
    public int MaxTokens { get; set; } = 5;
    public double? TopP { get; set; } = 1.0;

    public bool IncludeExamplesInPrompt { get; set; } = true;
    public bool UseClarificationPrecheck { get; set; } = true;
}
