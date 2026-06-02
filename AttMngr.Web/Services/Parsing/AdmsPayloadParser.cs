namespace AttMngr.Web.Services.Parsing;

public class AdmsPayloadParser(IEnumerable<IAdmsLineParser> lineParsers) : IAdmsPayloadParser
{
    public IReadOnlyList<AdmsRecord> Parse(string payload)
    {
        var result = new List<AdmsRecord>();
        if (string.IsNullOrWhiteSpace(payload))
        {
            return result;
        }

        var lines = payload
            .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => !string.IsNullOrWhiteSpace(l));

        foreach (var line in lines)
        {
            foreach (var parser in lineParsers)
            {
                if (!parser.CanParse(line))
                {
                    continue;
                }

                var parsed = parser.Parse(line);
                if (parsed is not null)
                {
                    result.Add(parsed);
                }

                break;
            }
        }

        return result;
    }
}
