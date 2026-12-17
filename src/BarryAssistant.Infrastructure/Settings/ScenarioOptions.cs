namespace BarryAssistant.Infrastructure.Settings;

public sealed class ScenarioOptions
{
    public const string SectionName = "Scenario";

    /// <summary>Path to the script JSON, absolute or relative to the application folder.</summary>
    public string Path { get; set; } = "Assets/ChatScripts/defaultscript.json";
}
