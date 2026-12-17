using System.Text.Json;
using BarryAssistant.Application.Abstractions;
using BarryAssistant.Domain.Conversation;
using BarryAssistant.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace BarryAssistant.Infrastructure.Scenarios;

/// <summary>Loads and validates the conversation script once, then serves it from memory.</summary>
public sealed class JsonScenarioRepository : IScenarioRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly Lazy<ChatScenario> _scenario;

    public JsonScenarioRepository(IOptions<ScenarioOptions> options)
    {
        var path = options.Value.Path;
        _scenario = new Lazy<ChatScenario>(() => Load(path), LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public ChatScenario Scenario => _scenario.Value;

    private static ChatScenario Load(string configuredPath)
    {
        var path = System.IO.Path.IsPathRooted(configuredPath)
            ? configuredPath
            : System.IO.Path.Combine(AppContext.BaseDirectory, configuredPath);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException("The conversation script was not found.", path);
        }

        using var stream = File.OpenRead(path);
        var scenario = JsonSerializer.Deserialize<ChatScenario>(stream, SerializerOptions)
            ?? throw new InvalidDataException($"The conversation script '{path}' is empty.");

        var errors = scenario.Validate();
        if (errors.Count > 0)
        {
            throw new InvalidDataException($"The conversation script '{path}' is invalid: {string.Join(" ", errors)}");
        }

        return scenario;
    }
}
