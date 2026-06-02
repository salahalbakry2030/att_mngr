using AttMngr.Web.Models.Entities;

namespace AttMngr.Web.Services.Queue;

public interface ICommandQueueService
{
    Task QueueUserTransferAsync(int deviceId, int userId, CancellationToken cancellationToken = default);
    Task<DeviceCommand?> DequeueNextPendingCommandAsync(string serialNumber, CancellationToken cancellationToken = default);
    Task HandleCommandResultAsync(Device device, int? commandId, bool success, string rawResult, CancellationToken cancellationToken = default);
}
