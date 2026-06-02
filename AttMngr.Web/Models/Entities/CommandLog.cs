namespace AttMngr.Web.Models.Entities;

public class CommandLog
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public int? DeviceCommandId { get; set; }
    public bool IsSuccess { get; set; }
    public string RawResult { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public Device Device { get; set; } = null!;
    public DeviceCommand? DeviceCommand { get; set; }
}
