using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BarryAssistant.Application.Abstractions;

namespace BarryAssistant.Infrastructure.Llm;

/// <summary>
/// Shared HTTP/JSON handling for chat-completion APIs that use the OpenAI wire format.
/// Subclasses only supply the endpoint, authentication and model settings.
/// </summary>
public abstract class OpenAiCompatibleChatClient : ILlmClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly HttpClient _httpClient;

    protected OpenAiCompatibleChatClient(HttpClient httpClient) => _httpClient = httpClient;

    protected abstract Uri RequestUri { get; }

    protected abstract void Authenticate(HttpRequestMessage request);

    protected abstract ChatCompletionRequest CreateBody(LlmRequest request);

    protected static ChatMessageDto[] ToMessages(LlmRequest request) => new[]
    {
        new ChatMessageDto("system", request.SystemPrompt),
        new ChatMessageDto("user", request.UserMessage),
    };

    public async Task<string> CompleteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(CreateBody(request), SerializerOptions);

        using var message = new HttpRequestMessage(HttpMethod.Post, RequestUri)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json"),
        };
        Authenticate(message);

        using var response = await _httpClient.SendAsync(message, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new LlmException($"The LLM service returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).");
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return ParseContent(body);
    }

    private static string ParseContent(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        {
            throw new LlmException("The LLM service returned a response in an unexpected format.", ex);
        }
    }

    protected static void SetBearer(HttpRequestMessage request, string token) =>
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
}
