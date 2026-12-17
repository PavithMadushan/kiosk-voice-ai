using BarryAssistant.Application.Abstractions;
using BarryAssistant.Infrastructure.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.Llm;

/// <summary>
/// The one place where LLM timeouts, retries and error translation happen.
/// Every failure surfaces as <see cref="LlmException"/>; caller cancellation is passed through.
/// </summary>
public sealed class ResilientLlmClient : ILlmClient
{
    private readonly ILlmClient _inner;
    private readonly LlmResilienceOptions _options;
    private readonly ILogger<ResilientLlmClient> _logger;

    public ResilientLlmClient(ILlmClient inner, IOptions<LlmResilienceOptions> options, ILogger<ResilientLlmClient> logger)
    {
        _inner = inner;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> CompleteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var attempts = Math.Max(0, _options.MaxRetries) + 1;
        LlmException? last = null;

        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

            try
            {
                return await _inner.CompleteAsync(request, timeout.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                last = new LlmException($"The LLM request timed out after {_options.TimeoutSeconds}s.", ex);
            }
            catch (LlmException ex)
            {
                last = ex;
            }
            catch (HttpRequestException ex)
            {
                last = new LlmException("The LLM service could not be reached.", ex);
            }
            catch (Exception ex)
            {
                last = new LlmException("Unexpected error while calling the LLM service.", ex);
            }

            _logger.LogWarning(last, "LLM call failed (attempt {Attempt}/{Attempts}).", attempt, attempts);

            if (attempt < attempts)
            {
                await Task.Delay(_options.RetryDelayMilliseconds, cancellationToken).ConfigureAwait(false);
            }
        }

        throw last ?? new LlmException("The LLM call failed.");
    }
}
