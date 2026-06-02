using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Services.Parsing;

public class BioDataLineParser : IAdmsLineParser
{
    public bool CanParse(string line) => line.StartsWith("BIODATA", StringComparison.OrdinalIgnoreCase);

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
        var type = ParseType(parts.ElementAtOrDefault(3));
        var valid = !string.Equals(parts.ElementAtOrDefault(4), "0", StringComparison.OrdinalIgnoreCase);
        var templateData = parts.LastOrDefault()?.Trim();

        if (string.IsNullOrWhiteSpace(templateData))
        {
            return null;
        }

        return new BiometricRecord(pin, type, BiometricFormat.BioData, position, valid, templateData);
    }

    private static BiometricType ParseType(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return BiometricType.Unknown;
        }

        if (raw.Contains("face", StringComparison.OrdinalIgnoreCase))
        {
            return BiometricType.Face;
        }

        if (raw.Contains("palm", StringComparison.OrdinalIgnoreCase))
        {
            return BiometricType.Palm;
        }

        return BiometricType.Finger;
    }
}
