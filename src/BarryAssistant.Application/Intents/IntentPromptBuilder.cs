using System.Text;
using BarryAssistant.Domain.Intents;

namespace BarryAssistant.Application.Intents;

/// <summary>The single place where the intent-classification prompt is defined.</summary>
public sealed class IntentPromptBuilder : IIntentPromptBuilder
{
    private const string Role = "You are an intent classifier for a parking kiosk voice assistant.";
    private const string Instruction = "Your job is to map the user's sentence into ONE of the following EXACT intent labels:";

    private static readonly string[] Rules =
    {
        "- Output ONLY the intent label, nothing else.",
        "- If you are not sure, return Unclear",
    };

    public string Build(IReadOnlyDictionary<string, IntentPattern> intents, bool includeExamples)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Role);
        sb.AppendLine();
        sb.AppendLine(Instruction);

        foreach (var label in intents.Keys)
        {
            sb.AppendLine($"- {label}");
        }

        sb.AppendLine();
        sb.AppendLine("RULES:");
        foreach (var rule in Rules)
        {
            sb.AppendLine(rule);
        }

        if (!includeExamples)
        {
            return sb.ToString();
        }

        sb.AppendLine();
        sb.AppendLine("INTENT DESCRIPTIONS AND EXAMPLES:");

        foreach (var (label, pattern) in intents)
        {
            sb.AppendLine();
            sb.AppendLine($"Intent label: {label}");

            if (!string.IsNullOrWhiteSpace(pattern.Description))
            {
                sb.AppendLine($"Description: {pattern.Description}");
            }

            if (pattern.Examples.Length > 0)
            {
                sb.AppendLine("Examples:");
                foreach (var example in pattern.Examples)
                {
                    sb.AppendLine($"User: {example}");
                    sb.AppendLine($"Intent: {label}");
                }
            }
        }

        return sb.ToString();
    }
}
