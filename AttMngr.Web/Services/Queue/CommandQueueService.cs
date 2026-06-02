using AttMngr.Web.Data;
using AttMngr.Web.Models.Entities;
using AttMngr.Web.Models.Enums;
using AttMngr.Web.Services.Commands;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Services.Queue;

public class CommandQueueService(
    AppDbContext db,
    IAdmsCommandBuilder commandBuilder,
    ILogger<CommandQueueService> logger) : ICommandQueueService
{
    public async Task QueueUserTransferAsync(int deviceId, int userId, CancellationToken cancellationToken = default)
    {
        var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken)
            ?? throw new InvalidOperationException($"Device {deviceId} was not found.");

        var user = await db.Users
            .Include(u => u.BiometricTemplates)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException($"User {userId} was not found.");

        var commands = commandBuilder.BuildTransferCommands(user, user.BiometricTemplates.ToList());
        foreach (var commandText in commands)
        {
            db.DeviceCommands.Add(new DeviceCommand
            {
                DeviceId = device.Id,
                CommandText = commandText,
                Status = CommandStatus.Pending,
                QueuedAtUtc = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Queued {Count} command(s) for user {Pin} to device {SerialNumber}.", commands.Count, user.Pin, device.SerialNumber);
    }

    public async Task<DeviceCommand?> DequeueNextPendingCommandAsync(string serialNumber, CancellationToken cancellationToken = default)
    {
        var device = await db.Devices.FirstOrDefaultAsync(d => d.SerialNumber == serialNumber, cancellationToken);
        if (device is null)
        {
            return null;
        }

        var cmd = await db.DeviceCommands
            .Where(c => c.DeviceId == device.Id && c.Status == CommandStatus.Pending)
            .OrderBy(c => c.QueuedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (cmd is null)
        {
            return null;
        }

        cmd.Status = CommandStatus.Sent;
        cmd.SentAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return cmd;
    }

    public async Task HandleCommandResultAsync(Device device, int? commandId, bool success, string rawResult, CancellationToken cancellationToken = default)
    {
        DeviceCommand? command = null;
        if (commandId.HasValue)
        {
            command = await db.DeviceCommands
                .FirstOrDefaultAsync(c => c.Id == commandId.Value && c.DeviceId == device.Id, cancellationToken);
        }

        if (command is not null)
        {
            command.Status = success ? CommandStatus.Acknowledged : CommandStatus.Failed;
            command.CompletedAtUtc = DateTime.UtcNow;
        }

        db.CommandLogs.Add(new CommandLog
        {
            DeviceId = device.Id,
            DeviceCommandId = command?.Id,
            IsSuccess = success,
            RawResult = rawResult
        });

        await db.SaveChangesAsync(cancellationToken);
    }
}
