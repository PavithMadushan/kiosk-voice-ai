using Microsoft.Extensions.Configuration;

namespace BarryAssistant.Infrastructure.Settings;

/// <summary>Reports missing required settings before the application starts.</summary>
public static class ConfigurationValidator
{
    private const string Hint =
        "Set it in appsettings.Local.json, dotnet user-secrets, or the environment variable ";

    public static IReadOnlyList<string> Validate(IConfiguration configuration)
    {
        var errors = new List<string>();

        var speech = configuration.GetSection(SpeechOptions.SectionName).Get<SpeechOptions>() ?? new SpeechOptions();
        Require(errors, speech.Key, "Speech:Key", "BARRY_Speech__Key");
        Require(errors, speech.Region, "Speech:Region", "BARRY_Speech__Region");

        var provider = configuration.GetSection(IntentOptions.SectionName).Get<IntentOptions>()?.Provider ?? IntentProvider.RuleBased;

        switch (provider)
        {
            case IntentProvider.AzureOpenAI:
                var azure = configuration.GetSection(AzureOpenAiOptions.SectionName).Get<AzureOpenAiOptions>() ?? new AzureOpenAiOptions();
                Require(errors, azure.Endpoint, "AzureOpenAI:Endpoint", "BARRY_AzureOpenAI__Endpoint");
                Require(errors, azure.ApiKey, "AzureOpenAI:ApiKey", "BARRY_AzureOpenAI__ApiKey");
                Require(errors, azure.DeploymentName, "AzureOpenAI:DeploymentName", "BARRY_AzureOpenAI__DeploymentName");
                break;

            case IntentProvider.Groq:
                var groq = configuration.GetSection(GroqOptions.SectionName).Get<GroqOptions>() ?? new GroqOptions();
                Require(errors, groq.ApiKey, "Groq:ApiKey", "BARRY_Groq__ApiKey");
                Require(errors, groq.ApiUrl, "Groq:ApiUrl", "BARRY_Groq__ApiUrl");
                Require(errors, groq.ModelName, "Groq:ModelName", "BARRY_Groq__ModelName");
                break;
        }

        return errors;
    }

    private static void Require(List<string> errors, string value, string key, string environmentVariable)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{key} is not configured. {Hint}{environmentVariable}.");
        }
    }
}
