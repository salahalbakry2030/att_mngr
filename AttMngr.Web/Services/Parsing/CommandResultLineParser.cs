namespace AttMngr.Web.Services.Parsing;

public class CommandResultLineParser : IAdmsLineParser
{
    public bool CanParse(string line) => line.StartsWith("CMDRESULT", StringComparison.OrdinalIgnoreCase);

    public AdmsRecord? Parse(string line)
    {
        var parts = line.Split('\t');
        var cmdId = int.TryParse(parts.ElementAtOrDefault(1), out var id) ? id : (int?)null;
        var success = !string.Equals(parts.ElementAtOrDefault(2), "0", StringComparison.OrdinalIgnoreCase);
        return new CommandResultRecord(cmdId, success, line);
    }
}
