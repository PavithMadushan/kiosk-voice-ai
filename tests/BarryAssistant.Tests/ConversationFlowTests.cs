using BarryAssistant.Domain.Conversation;
using BarryAssistant.Domain.Intents;
using Xunit;

namespace BarryAssistant.Tests;

public class ConversationFlowTests
{
    [Fact]
    public void Starts_at_greeting()
    {
        var flow = new ConversationFlow(TestScenarios.Create());

        Assert.Equal(ConversationFlow.StartStateName, flow.CurrentStateName);
    }

    [Fact]
    public void Advance_follows_matching_transition()
    {
        var flow = new ConversationFlow(TestScenarios.Create());

        flow.Advance(IntentLabels.CantFindTicket);

        Assert.Equal("Help", flow.CurrentStateName);
    }

    [Fact]
    public void Advance_uses_unclear_transition_for_unknown_intent()
    {
        var flow = new ConversationFlow(TestScenarios.Create());

        flow.Advance("SomethingNobodyDefined");

        Assert.Equal("Escalate", flow.CurrentStateName);
    }

    [Fact]
    public void Advance_restarts_when_no_unclear_transition_exists()
    {
        var flow = new ConversationFlow(TestScenarios.Create());
        flow.Advance(IntentLabels.CantFindTicket); // "Help" has no transitions

        flow.Advance(IntentLabels.Yes);

        Assert.Equal(ConversationFlow.StartStateName, flow.CurrentStateName);
    }

    [Fact]
    public void Validate_reports_transitions_to_unknown_states()
    {
        var scenario = TestScenarios.Create();
        scenario.States["Greeting"].Transitions["Yes"] = "Nowhere";

        var errors = scenario.Validate();

        Assert.Contains(errors, e => e.Contains("Nowhere"));
    }
}
