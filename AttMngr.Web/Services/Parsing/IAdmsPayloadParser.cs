namespace AttMngr.Web.Services.Parsing;

public interface IAdmsPayloadParser
{
    IReadOnlyList<AdmsRecord> Parse(string payload);
}
