namespace BarryAssistant.Domain.Intents;

/// <summary>The closed set of intent labels the assistant understands.</summary>
public static class IntentLabels
{
    public const string Yes = "Yes";
    public const string No = "No";
    public const string CantFindTicket = "CantFindTicket";
    public const string SomethingElse = "SomethingElse";
    public const string ReceiptQuery = "ReceiptQuery";
    public const string Unclear = "Unclear";

    /// <summary>Prefix added to a label when the assistant should ask a clarifying question.</summary>
    public const string ClarifyPrefix = "Clarify";

    private static readonly Dictionary<string, string> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        [Yes] = Yes,
        [No] = No,
        [CantFindTicket] = CantFindTicket,
        [SomethingElse] = SomethingElse,
        [ReceiptQuery] = ReceiptQuery,
        [Unclear] = Unclear,
        [ClarifyPrefix + CantFindTicket] = ClarifyPrefix + CantFindTicket,
        [ClarifyPrefix + ReceiptQuery] = ClarifyPrefix + ReceiptQuery,
        [ClarifyPrefix + SomethingElse] = ClarifyPrefix + SomethingElse,
    };

    /// <summary>Maps free text to the canonical label (case-insensitive). Returns false if unknown.</summary>
    public static bool TryNormalize(string? raw, out string label)
    {
        if (!string.IsNullOrWhiteSpace(raw) && Known.TryGetValue(raw.Trim(), out var found))
        {
            label = found;
            return true;
        }

        label = Unclear;
        return false;
    }
}
