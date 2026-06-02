namespace AttMngr.Web.Services.Parsing;

public interface IAdmsLineParser
{
    bool CanParse(string line);
    AdmsRecord? Parse(string line);
}
