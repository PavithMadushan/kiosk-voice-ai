using BarryAssistant.Application.Abstractions;
using BarryAssistant.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.Llm;

/// <summary>Chat completions against an Azure OpenAI deployment.</summary>
public sealed class AzureOpenAiLlmClient : OpenAiCompatibleChatClient
{
    private readonly AzureOpenAiOptions _options;
    private readonly Uri _requestUri;

    public AzureOpenAiLlmClient(HttpClient httpClient, IOptions<AzureOpenAiOptions> options)
        : base(httpClient)
    {
        _options = options.Value;
        _requestUri = new Uri(
            $"{_options.Endpoint.TrimEnd('/')}/openai/deployments/{_options.DeploymentName}" +
            $"/chat/completions?api-version={_options.ApiVersion}");
    }

    protected override Uri RequestUri => _requestUri;

    protected override void Authenticate(HttpRequestMessage request) =>
        request.Headers.Add("api-key", _options.ApiKey);

    protected override ChatCompletionRequest CreateBody(LlmRequest request) => new()
    {
        Messages = ToMessages(request).ToList(),
        Temperature = _options.Temperature,
        MaxTokens = _options.MaxTokens,
        TopP = _options.TopP,
    };
}
