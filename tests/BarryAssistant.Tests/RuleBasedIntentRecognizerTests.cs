using BarryAssistant.Application.Intents;
using BarryAssistant.Domain.Intents;
using Xunit;

namespace BarryAssistant.Tests;

public class RuleBasedIntentRecognizerTests
{
    private static RuleBasedIntentRecognizer CreateRecognizer()
    {
        var scenarios = new InMemoryScenarioRepository(TestScenarios.Create());
        return new RuleBasedIntentRecognizer(scenarios, new ClarificationService(scenarios));
    }

    [Theory]
    [InlineData("yes please", IntentLabels.Yes)]
    [InlineData("nope", IntentLabels.No)]
    [InlineData("I lost my ticket", IntentLabels.CantFindTicket)]
    [InlineData("I need a receipt", IntentLabels.ReceiptQuery)]
    [InlineData("", IntentLabels.Unclear)]
    [InlineData("the weather is nice", IntentLabels.Unclear)]
    public void Recognizes_expected_intent(string speech, string expected)
    {
        Assert.Equal(expected, CreateRecognizer().Recognize(speech));
    }

    [Fact]
    public void Problem_without_ticket_asks_for_clarification()
    {
        Assert.Equal("ClarifyCantFindTicket", CreateRecognizer().Recognize("it is missing"));
    }
}
