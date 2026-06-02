using AttMngr.Web.Models.Enums;

namespace AttMngr.Web.Services.Parsing;

public abstract record AdmsRecord;

public record UserInfoRecord(
    string Pin,
    string? Name,
    string? Password,
    int? Privilege,
    string? Card,
    string? Group,
    string? TimeZone) : AdmsRecord;

public record BiometricRecord(
    string Pin,
    BiometricType Type,
    BiometricFormat Format,
    int? Position,
    bool IsValid,
    string TemplateData) : AdmsRecord;

public record OptionRecord(string Key, string Value) : AdmsRecord;

public record CommandResultRecord(int? CommandId, bool IsSuccess, string Raw) : AdmsRecord;
