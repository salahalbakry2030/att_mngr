using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Models.Entities;

public class BiometricTemplate
{
    public int Id { get; set; }
    public int AttendanceUserId { get; set; }
    public BiometricType Type { get; set; }
    public BiometricFormat Format { get; set; }
    public int? Position { get; set; }
    public bool IsValid { get; set; } = true;
    public string TemplateData { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public AttendanceUser AttendanceUser { get; set; } = null!;
}
