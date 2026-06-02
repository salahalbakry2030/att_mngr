using AttMngr.Web.Models.Entities;

namespace AttMngr.Web.Services.Commands;

public interface IAdmsCommandBuilder
{
    IReadOnlyCollection<string> BuildTransferCommands(AttendanceUser user, IReadOnlyCollection<BiometricTemplate> templates);
}
