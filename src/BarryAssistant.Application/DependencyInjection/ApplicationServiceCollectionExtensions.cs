using BarryAssistant.Application.Conversation;
using BarryAssistant.Application.Intents;
using Microsoft.Extensions.DependencyInjection;

namespace BarryAssistant.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    /// <summary>Registers the layer-independent application services.</summary>
    public static IServiceCollection AddBarryApplication(this IServiceCollection services)
    {
        services.AddOptions<ConversationOptions>();
        services.AddSingleton<ClarificationService>();
        services.AddSingleton<RuleBasedIntentRecognizer>();
        services.AddSingleton<IIntentPromptBuilder, IntentPromptBuilder>();
        services.AddTransient<ConversationService>();
        return services;
    }
}
