using BarryAssistant.Application.Intents;
using Xunit;

namespace BarryAssistant.Tests;

public class IntentPromptBuilderTests
{
    [Fact]
    public void Lists_labels_and_omits_examples_when_disabled()
    {
        var prompt = new IntentPromptBuilder().Build(TestScenarios.Create().Intents, includeExamples: false);

        Assert.Contains("- CantFindTicket", prompt);
        Assert.DoesNotContain("INTENT DESCRIPTIONS AND EXAMPLES", prompt);
    }

    [Fact]
    public void Includes_examples_section_when_enabled()
    {
        var prompt = new IntentPromptBuilder().Build(TestScenarios.Create().Intents, includeExamples: true);

        Assert.Contains("INTENT DESCRIPTIONS AND EXAMPLES", prompt);
    }
}
