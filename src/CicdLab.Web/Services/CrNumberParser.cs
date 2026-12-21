using System.Text.RegularExpressions;

namespace CicdLab.Web.Services;

public interface ICrNumberParser
{
    /// <summary>Extracts a CR number such as "CR-12345" from free text (e.g. a commit message or PR title).</summary>
    bool TryParse(string? text, out string crNumber);
}

public sealed partial class CrNumberParser : ICrNumberParser
{
    [GeneratedRegex(@"\bCR-(\d{3,8})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 200)]
    private static partial Regex CrPattern();

    public bool TryParse(string? text, out string crNumber)
    {
        crNumber = string.Empty;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var m = CrPattern().Match(text);
        if (!m.Success) return false;

        crNumber = $"CR-{m.Groups[1].Value}";
        return true;
    }
}
