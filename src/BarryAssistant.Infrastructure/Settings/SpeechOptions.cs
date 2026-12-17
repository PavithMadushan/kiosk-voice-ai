namespace BarryAssistant.Infrastructure.Settings;

/// <summary>Azure Speech configuration. <see cref="Key"/> is a secret and must never be committed.</summary>
public sealed class SpeechOptions
{
    public const string SectionName = "Speech";

    public string Key { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string VoiceName { get; set; } = "en-AU-WilliamNeural";
    public string SsmlLanguage { get; set; } = "en-AU";
    public string RecognitionLanguage { get; set; } = "en-US";
    public int EndSilenceTimeoutMs { get; set; } = 7000;
    public int WarmUpTimeoutSeconds { get; set; } = 40;

    /// <summary>Recognised text shorter than this is treated as background noise.</summary>
    public int MinimumUtteranceLength { get; set; } = 3;
}
