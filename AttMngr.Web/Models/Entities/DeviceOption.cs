namespace AttMngr.Web.Models.Entities;

public class DeviceOption
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public Device Device { get; set; } = null!;
}
