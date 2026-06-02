using AttMngr.Web.Data;
using AttMngr.Web.Models.Entities;
using AttMngr.Web.Services.Parsing;
using AttMngr.Web.Services.Queue;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Services;

public class AdmsIngestionService(
    AppDbContext db,
    IDeviceService deviceService,
    IAdmsPayloadParser payloadParser,
    ICommandQueueService commandQueueService,
    ILogger<AdmsIngestionService> logger) : IAdmsIngestionService
{
    public async Task IngestAsync(string serialNumber, string? ipAddress, IDictionary<string, string?> metadata, string payload, CancellationToken cancellationToken = default)
    {
        var device = await deviceService.TouchDeviceAsync(
            serialNumber,
            "cdata",
            ipAddress,
            metadata,
            SummarizePayload(payload),
            cancellationToken);

        var records = payloadParser.Parse(payload);
        foreach (var record in records)
        {
            switch (record)
            {
                case UserInfoRecord userInfo:
                    await UpsertUserAsync(userInfo, cancellationToken);
                    break;
                case BiometricRecord biometric:
                    await UpsertTemplateAsync(biometric, cancellationToken);
                    break;
                case OptionRecord option:
                    await deviceService.TouchDeviceAsync(serialNumber, "option", ipAddress, new Dictionary<string, string?> { [option.Key] = option.Value }, null, cancellationToken);
                    break;
                case CommandResultRecord result:
                    await commandQueueService.HandleCommandResultAsync(device, result.CommandId, result.IsSuccess, result.Raw, cancellationToken);
                    break;
            }
        }

        await deviceService.MarkOfflineStaleDevicesAsync(TimeSpan.FromMinutes(3), cancellationToken);
        logger.LogInformation("Processed {Count} ADMS records for device {SerialNumber}.", records.Count, serialNumber);
    }

    private async Task UpsertUserAsync(UserInfoRecord record, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Pin == record.Pin, cancellationToken);
        if (user is null)
        {
            user = new AttendanceUser
            {
                Pin = record.Pin,
                CreatedUtc = DateTime.UtcNow
            };
            db.Users.Add(user);
        }

        user.Name = record.Name;
        user.Password = record.Password;
        user.Privilege = record.Privilege;
        user.CardNumber = record.Card;
        user.Group = record.Group;
        user.TimeZone = record.TimeZone;
        user.UpdatedUtc = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task UpsertTemplateAsync(BiometricRecord record, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Pin == record.Pin, cancellationToken);
        if (user is null)
        {
            user = new AttendanceUser
            {
                Pin = record.Pin,
                Name = $"User {record.Pin}",
                CreatedUtc = DateTime.UtcNow,
                UpdatedUtc = DateTime.UtcNow
            };

            db.Users.Add(user);
            await db.SaveChangesAsync(cancellationToken);
        }

        var existing = await db.BiometricTemplates.FirstOrDefaultAsync(t =>
            t.AttendanceUserId == user.Id
            && t.Format == record.Format
            && t.Type == record.Type
            && t.Position == record.Position,
            cancellationToken);

        if (existing is null)
        {
            db.BiometricTemplates.Add(new BiometricTemplate
            {
                AttendanceUserId = user.Id,
                Type = record.Type,
                Format = record.Format,
                Position = record.Position,
                IsValid = record.IsValid,
                TemplateData = record.TemplateData,
                CreatedUtc = DateTime.UtcNow,
                UpdatedUtc = DateTime.UtcNow
            });
        }
        else
        {
            existing.IsValid = record.IsValid;
            existing.TemplateData = record.TemplateData;
            existing.UpdatedUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static string SummarizePayload(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return "empty";
        }

        var lines = payload.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);
        return $"{lines.Length} line(s)";
    }
}
