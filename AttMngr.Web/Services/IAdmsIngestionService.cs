namespace AttMngr.Web.Services;

public interface IAdmsIngestionService
{
    Task IngestAsync(string serialNumber, string? ipAddress, IDictionary<string, string?> metadata, string payload, CancellationToken cancellationToken = default);
}
