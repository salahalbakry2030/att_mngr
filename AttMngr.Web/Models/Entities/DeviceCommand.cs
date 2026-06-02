using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Models.Entities;

public class DeviceCommand
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string CommandText { get; set; } = string.Empty;
    public CommandStatus Status { get; set; } = CommandStatus.Pending;
    public DateTime QueuedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SentAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public Device Device { get; set; } = null!;
}
