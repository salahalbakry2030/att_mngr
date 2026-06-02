namespace AttMngr.Web.Services.Parsing;

public class OptionLineParser : IAdmsLineParser
{
    public bool CanParse(string line) => line.Contains('=') && !line.Contains('\t');

    public AdmsRecord? Parse(string line)
    {
        var idx = line.IndexOf('=');
        if (idx <= 0)
        {
            return null;
        }

        var key = line[..idx].Trim();
        var value = line[(idx + 1)..].Trim();
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        return new OptionRecord(key, value);
    }
}
