using BarryAssistant.Domain.Conversation;

namespace BarryAssistant.Application.Abstractions;

/// <summary>Provides the conversation script (states and intent definitions).</summary>
public interface IScenarioRepository
{
    ChatScenario Scenario { get; }
}
