using AttMngr.Web.Models.Entities;
using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Services.Commands;

public class AdmsCommandBuilder : IAdmsCommandBuilder
{
    public IReadOnlyCollection<string> BuildTransferCommands(AttendanceUser user, IReadOnlyCollection<BiometricTemplate> templates)
    {
        var commands = new List<string>
        {
            BuildUserInfoCommand(user)
        };

        foreach (var template in templates)
        {
            commands.Add(BuildTemplateCommand(user.Pin, template));
        }

        return commands;
    }

    private static string BuildUserInfoCommand(AttendanceUser user)
    {
        return $"DATA UPDATE USERINFO PIN={Escape(user.Pin)}\tName={Escape(user.Name)}\tPasswd={Escape(user.Password)}\tPri={user.Privilege ?? 0}\tCard={Escape(user.CardNumber)}\tGrp={Escape(user.Group)}\tTZ={Escape(user.TimeZone)}";
    }

    private static string BuildTemplateCommand(string pin, BiometricTemplate template)
    {
        if (template.Format == BiometricFormat.FingerTmp)
        {
            return $"DATA UPDATE FINGERTMP PIN={Escape(pin)}\tFID={template.Position ?? 0}\tTMP={template.TemplateData}";
        }

        var bioType = template.Type switch
        {
            BiometricType.Face => "Face",
            BiometricType.Palm => "Palm",
            _ => "Finger"
        };

        return $"DATA UPDATE BIODATA PIN={Escape(pin)}\tNo={template.Position ?? 0}\tType={bioType}\tValid={(template.IsValid ? 1 : 0)}\tData={template.TemplateData}";
    }

    private static string Escape(string? value) => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Replace("\t", " ").Trim();
}
