using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Services.Parsing;

public class FingerTmpLineParser : IAdmsLineParser
{
    public bool CanParse(string line) => line.StartsWith("FINGERTMP", StringComparison.OrdinalIgnoreCase);

    public AdmsRecord? Parse(string line)
    {
        var parts = line.Split('\t');
        if (parts.Length < 3)
        {
            return null;
        }

        var pin = parts.ElementAtOrDefault(1)?.Trim();
        if (string.IsNullOrWhiteSpace(pin))
        {
            return null;
        }

        var position = int.TryParse(parts.ElementAtOrDefault(2), out var idx) ? idx : (int?)null;
        var templateData = parts.LastOrDefault()?.Trim();
        if (string.IsNullOrWhiteSpace(templateData))
        {
            return null;
        }

        return new BiometricRecord(pin, BiometricType.Finger, BiometricFormat.FingerTmp, position, true, templateData);
    }
}
