namespace BarryAssistant.Application.Abstractions;

/// <summary>A single system + user prompt sent to a chat model.</summary>
public sealed record LlmRequest(string SystemPrompt, string UserMessage);

/// <summary>Provider-agnostic chat-completion client. Implementations throw <see cref="LlmException"/> on failure.</summary>
public interface ILlmClient
{
    Task<string> CompleteAsync(LlmRequest request, CancellationToken cancellationToken = default);
}

/// <summary>Raised when an LLM call fails, times out or returns an unusable response.</summary>
public class LlmException : Exception
{
    public LlmException(string message) : base(message) { }

    public LlmException(string message, Exception innerException) : base(message, innerException) { }
}
