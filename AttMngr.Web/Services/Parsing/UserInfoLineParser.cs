namespace AttMngr.Web.Services.Parsing;

public class UserInfoLineParser : IAdmsLineParser
{
    public bool CanParse(string line) => line.StartsWith("USERINFO", StringComparison.OrdinalIgnoreCase);

    public AdmsRecord? Parse(string line)
    {
        var parts = line.Split('\t');
        if (parts.Length < 2)
        {
            return null;
        }

        var pin = parts.ElementAtOrDefault(1)?.Trim();
        if (string.IsNullOrWhiteSpace(pin))
        {
            return null;
        }

        var name = parts.ElementAtOrDefault(2)?.Trim();
        var password = parts.ElementAtOrDefault(3)?.Trim();
        var privilege = int.TryParse(parts.ElementAtOrDefault(4), out var p) ? p : (int?)null;
        var card = parts.ElementAtOrDefault(5)?.Trim();
        var group = parts.ElementAtOrDefault(6)?.Trim();
        var timeZone = parts.ElementAtOrDefault(7)?.Trim();

        return new UserInfoRecord(pin, name, password, privilege, card, group, timeZone);
    }
}
