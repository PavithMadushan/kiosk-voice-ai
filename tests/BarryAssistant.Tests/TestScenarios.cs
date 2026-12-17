using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Conversation;
using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Tests;

internal sealed class InMemoryScenarioRepository : IScenarioRepository
{
    public InMemoryScenarioRepository(ChatScenario scenario) => Scenario = scenario;

    public ChatScenario Scenario { get; }
}

internal static class TestScenarios
{
    public static ChatScenario Create() => new()
    {
        Intents =
        {
            [IntentLabels.Yes] = new IntentPattern { MustContainAny = new[] { "yes", "yeah" } },
            [IntentLabels.No] = new IntentPattern { MustContainAny = new[] { "nope" } },
            [IntentLabels.CantFindTicket] = new IntentPattern
            {
                MustContainAny = new[] { "ticket" },
                ProblemWords = new[] { "lost", "missing" },
                IsIncludedInClarification = true,
            },
            [IntentLabels.ReceiptQuery] = new IntentPattern
            {
                MustContainAny = new[] { "receipt" },
                ProblemWords = new[] { "need", "where" },
            },
        },
        States =
        {
            ["Greeting"] = new ChatState
            {
                BotMessage = "Hi",
                TimeoutSeconds = 5,
                Transitions =
                {
                    [IntentLabels.CantFindTicket] = "Help",
                    [IntentLabels.Unclear] = "Escalate",
                },
            },
            ["Help"] = new ChatState { BotMessage = "Help", TimeoutSeconds = 5 },
            ["Escalate"] = new ChatState { BotMessage = "Bye", Action = ConversationActions.TransferToCallCenter },
        },
    };
}
