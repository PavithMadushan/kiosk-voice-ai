using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Domain.Conversation;

/// <summary>Pure state machine that walks a <see cref="ChatScenario"/> based on recognised intents.</summary>
public sealed class ConversationFlow
{
    public const string StartStateName = "Greeting";

    private readonly ChatScenario _scenario;

    public ConversationFlow(ChatScenario scenario)
    {
        _scenario = scenario ?? throw new ArgumentNullException(nameof(scenario));

        if (!_scenario.States.ContainsKey(StartStateName))
        {
            throw new InvalidOperationException($"The scenario has no '{StartStateName}' state.");
        }

        CurrentStateName = StartStateName;
    }

    public string CurrentStateName { get; private set; }

    public ChatState CurrentState => _scenario.States[CurrentStateName];

    /// <summary>
    /// Moves to the state mapped to <paramref name="intent"/>. Unknown intents use the
    /// 'Unclear' transition, or restart at the greeting if none is defined.
    /// </summary>
    public void Advance(string intent)
    {
        var transitions = CurrentState.Transitions;

        var next = transitions.TryGetValue(intent, out var target) ? target
            : transitions.TryGetValue(IntentLabels.Unclear, out var unclear) ? unclear
            : StartStateName;

        if (!_scenario.States.ContainsKey(next))
        {
            throw new InvalidOperationException($"State '{CurrentStateName}' points to unknown state '{next}'.");
        }

        CurrentStateName = next;
    }
}
