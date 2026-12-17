using BarryAssistant.Application.Abstractions;
using BarryAssistant.Application.Conversation;
using BarryAssistant.Application.Intents;
using BarryAssistant.Infrastructure.Llm;
using BarryAssistant.Infrastructure.Scenarios;
using BarryAssistant.Infrastructure.Settings;
using BarryAssistant.Infrastructure.Speech;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>Registers configuration, speech, scenario storage and the selected intent recognizer.</summary>
    public static IServiceCollection AddBarryInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SpeechOptions>(configuration.GetSection(SpeechOptions.SectionName));
        services.Configure<AzureOpenAiOptions>(configuration.GetSection(AzureOpenAiOptions.SectionName));
        services.Configure<GroqOptions>(configuration.GetSection(GroqOptions.SectionName));
        services.Configure<LlmResilienceOptions>(configuration.GetSection(LlmResilienceOptions.SectionName));
        services.Configure<ScenarioOptions>(configuration.GetSection(ScenarioOptions.SectionName));
        services.Configure<ConversationOptions>(configuration.GetSection(ConversationOptions.SectionName));

        services.AddSingleton<IScenarioRepository, JsonScenarioRepository>();
        services.AddSingleton<ISpeechService, AzureSpeechService>();

        var provider = configuration.GetSection(IntentOptions.SectionName).Get<IntentOptions>()?.Provider
            ?? IntentProvider.RuleBased;

        switch (provider)
        {
            case IntentProvider.AzureOpenAI:
                AddLlmRecognizer<AzureOpenAiLlmClient>(services, sp =>
                {
                    var o = sp.GetRequiredService<IOptions<AzureOpenAiOptions>>().Value;
                    return new LlmIntentSettings(o.IncludeExamplesInPrompt, o.UseClarificationPrecheck);
                });
                break;

            case IntentProvider.Groq:
                AddLlmRecognizer<GroqLlmClient>(services, sp =>
                {
                    var o = sp.GetRequiredService<IOptions<GroqOptions>>().Value;
                    return new LlmIntentSettings(o.IncludeExamplesInPrompt, o.UseClarificationPrecheck);
                });
                break;

            default:
                services.AddSingleton<IIntentRecognizer>(sp => sp.GetRequiredService<RuleBasedIntentRecognizer>());
                break;
        }

        return services;
    }

    private static void AddLlmRecognizer<TClient>(IServiceCollection services, Func<IServiceProvider, LlmIntentSettings> settings)
        where TClient : class, ILlmClient
    {
        services.AddHttpClient<TClient>();

        // Every LLM call goes through the resilience decorator (timeout, retry, error translation).
        services.AddTransient<ILlmClient>(sp => new ResilientLlmClient(
            sp.GetRequiredService<TClient>(),
            sp.GetRequiredService<IOptions<LlmResilienceOptions>>(),
            sp.GetRequiredService<ILogger<ResilientLlmClient>>()));

        services.AddTransient<IIntentRecognizer>(sp => new LlmIntentRecognizer(
            sp.GetRequiredService<ILlmClient>(),
            sp.GetRequiredService<IScenarioRepository>(),
            sp.GetRequiredService<IIntentPromptBuilder>(),
            sp.GetRequiredService<ClarificationService>(),
            sp.GetRequiredService<RuleBasedIntentRecognizer>(),
            settings(sp),
            sp.GetRequiredService<ILogger<LlmIntentRecognizer>>()));
    }
}
