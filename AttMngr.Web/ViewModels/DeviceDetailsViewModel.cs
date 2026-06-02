using AttMngr.Web.Models.Entities;

namespace AttMngr.Web.ViewModels;

public class DeviceDetailsViewModel
{
    public Device Device { get; set; } = null!;
    public IReadOnlyCollection<AttendanceUser> Users { get; set; } = [];
}
