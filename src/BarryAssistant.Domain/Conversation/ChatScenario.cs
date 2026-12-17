using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Domain.Conversation;

/// <summary>A complete conversation script: intent definitions plus the state graph.</summary>
public sealed class ChatScenario
{
    public Dictionary<string, IntentPattern> Intents { get; set; } = new();
    public Dictionary<string, ChatState> States { get; set; } = new();

    /// <summary>Returns a list of structural problems (empty when the scenario is valid).</summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (!States.ContainsKey(ConversationFlow.StartStateName))
        {
            errors.Add($"Missing start state '{ConversationFlow.StartStateName}'.");
        }

        foreach (var (name, state) in States)
        {
            foreach (var (intent, target) in state.Transitions)
            {
                if (!States.ContainsKey(target))
                {
                    errors.Add($"State '{name}' transitions on '{intent}' to unknown state '{target}'.");
                }
            }
        }

        return errors;
    }
}

/// <summary>One step of the conversation.</summary>
public sealed class ChatState
{
    public string BotMessage { get; set; } = string.Empty;
    public string[] Buttons { get; set; } = Array.Empty<string>();
    public int TimeoutSeconds { get; set; }
    public string? Action { get; set; }

    /// <summary>Intent label to next state name.</summary>
    public Dictionary<string, string> Transitions { get; set; } = new();
}
