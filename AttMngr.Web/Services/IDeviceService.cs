using AttMngr.Web.Models.Entities;

namespace AttMngr.Web.Services;

public interface IDeviceService
{
    Task<Device> TouchDeviceAsync(string serialNumber, string source, string? ipAddress, IDictionary<string, string?> metadata, string? payloadSummary, CancellationToken cancellationToken = default);
    Task MarkOfflineStaleDevicesAsync(TimeSpan staleWindow, CancellationToken cancellationToken = default);
}
