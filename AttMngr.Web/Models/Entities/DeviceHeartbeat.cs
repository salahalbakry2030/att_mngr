namespace AttMngr.Web.Models.Entities;

public class DeviceHeartbeat
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public DateTime SeenAtUtc { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public string Source { get; set; } = string.Empty;
    public string? PayloadSummary { get; set; }

    public Device Device { get; set; } = null!;
}
