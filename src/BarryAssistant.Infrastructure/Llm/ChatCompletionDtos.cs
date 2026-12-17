using System.Text.Json.Serialization;

namespace BarryAssistant.Infrastructure.Llm;

/// <summary>Request body shared by OpenAI-compatible chat-completion APIs (Azure OpenAI, Groq).</summary>
public sealed class ChatCompletionRequest
{
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonPropertyName("messages")]
    public List<ChatMessageDto> Messages { get; init; } = new();

    [JsonPropertyName("temperature")]
    public double Temperature { get; init; }

    [JsonPropertyName("max_tokens")]
    public int MaxTokens { get; init; }

    [JsonPropertyName("top_p")]
    public double? TopP { get; init; }
}

public sealed class ChatMessageDto
{
    public ChatMessageDto(string role, string content)
    {
        Role = role;
        Content = content;
    }

    [JsonPropertyName("role")]
    public string Role { get; }

    [JsonPropertyName("content")]
    public string Content { get; }
}
