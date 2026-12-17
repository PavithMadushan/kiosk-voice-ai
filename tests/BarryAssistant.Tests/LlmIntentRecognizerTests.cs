using BarryAssistant.Application.Abstractions;
using BarryAssistant.Application.Intents;
using BarryAssistant.Domain.Intents;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BarryAssistant.Tests;

public class LlmIntentRecognizerTests
{
    private sealed class FakeLlmClient : ILlmClient
    {
        private readonly Func<string> _response;

        public FakeLlmClient(Func<string> response) => _response = response;

        public Task<string> CompleteAsync(LlmRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(_response());
    }

    private static LlmIntentRecognizer Create(ILlmClient client)
    {
        var scenarios = new InMemoryScenarioRepository(TestScenarios.Create());
        var clarification = new ClarificationService(scenarios);
        var rules = new RuleBasedIntentRecognizer(scenarios, clarification);

        return new LlmIntentRecognizer(
            client,
            scenarios,
            new IntentPromptBuilder(),
            clarification,
            rules,
            new LlmIntentSettings(IncludeExamplesInPrompt: true, UseClarificationPrecheck: false),
            NullLogger<LlmIntentRecognizer>.Instance);
    }

    [Fact]
    public async Task Maps_model_output_to_a_known_label()
    {
        var recognizer = Create(new FakeLlmClient(() => "  cantfindticket \n"));

        Assert.Equal(IntentLabels.CantFindTicket, await recognizer.RecognizeAsync("whatever"));
    }

    [Fact]
    public async Task Unknown_model_output_becomes_unclear()
    {
        var recognizer = Create(new FakeLlmClient(() => "banana"));

        Assert.Equal(IntentLabels.Unclear, await recognizer.RecognizeAsync("whatever"));
    }

    [Fact]
    public async Task Llm_failure_falls_back_to_rules()
    {
        var recognizer = Create(new FakeLlmClient(() => throw new LlmException("boom")));

        Assert.Equal(IntentLabels.CantFindTicket, await recognizer.RecognizeAsync("I lost my ticket"));
    }
}
