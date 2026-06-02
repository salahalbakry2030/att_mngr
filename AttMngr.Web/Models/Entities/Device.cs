namespace AttMngr.Web.Models.Entities;

public class Device
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? DeviceName { get; set; }
    public string? Platform { get; set; }
    public string? FirmwareVersion { get; set; }
    public string? IpAddress { get; set; }
    public bool IsOnline { get; set; }
    public DateTime LastSeenUtc { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public ICollection<DeviceHeartbeat> Heartbeats { get; set; } = new List<DeviceHeartbeat>();
    public ICollection<DeviceOption> Options { get; set; } = new List<DeviceOption>();
    public ICollection<DeviceCommand> Commands { get; set; } = new List<DeviceCommand>();
    public ICollection<CommandLog> CommandLogs { get; set; } = new List<CommandLog>();
}
