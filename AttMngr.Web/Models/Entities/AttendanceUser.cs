namespace AttMngr.Web.Models.Entities;

public class AttendanceUser
{
    public int Id { get; set; }
    public string Pin { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Password { get; set; }
    public int? Privilege { get; set; }
    public string? CardNumber { get; set; }
    public string? Group { get; set; }
    public string? TimeZone { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public ICollection<BiometricTemplate> BiometricTemplates { get; set; } = new List<BiometricTemplate>();
}
