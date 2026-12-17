using BarryAssistant.Application.Abstractions;
using BarryAssistant.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.Llm;

/// <summary>Chat completions against the Groq API.</summary>
public sealed class GroqLlmClient : OpenAiCompatibleChatClient
{
    private readonly GroqOptions _options;

    public GroqLlmClient(HttpClient httpClient, IOptions<GroqOptions> options)
        : base(httpClient)
    {
        _options = options.Value;
    }

    protected override Uri RequestUri => new(_options.ApiUrl);

    protected override void Authenticate(HttpRequestMessage request) =>
        SetBearer(request, _options.ApiKey);

    protected override ChatCompletionRequest CreateBody(LlmRequest request) => new()
    {
        Model = _options.ModelName,
        Messages = ToMessages(request).ToList(),
        Temperature = _options.Temperature,
        MaxTokens = _options.MaxTokens,
    };
}
