using AttMngr.Web.Data;
using AttMngr.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Services;

public class DeviceService(AppDbContext db) : IDeviceService
{
    public async Task<Device> TouchDeviceAsync(string serialNumber, string source, string? ipAddress, IDictionary<string, string?> metadata, string? payloadSummary, CancellationToken cancellationToken = default)
    {
        var normalizedSn = serialNumber.Trim();
        var device = await db.Devices
            .Include(d => d.Options)
            .FirstOrDefaultAsync(d => d.SerialNumber == normalizedSn, cancellationToken);

        if (device is null)
        {
            device = new Device
            {
                SerialNumber = normalizedSn,
                CreatedUtc = DateTime.UtcNow
            };

            db.Devices.Add(device);
        }

        var now = DateTime.UtcNow;
        device.IsOnline = true;
        device.LastSeenUtc = now;
        device.UpdatedUtc = now;
        device.IpAddress = ipAddress ?? device.IpAddress;
        device.DeviceName = GetMetadataValue(metadata, "deviceName", "DeviceName") ?? device.DeviceName;
        device.Platform = GetMetadataValue(metadata, "platform", "Platform") ?? device.Platform;
        device.FirmwareVersion = GetMetadataValue(metadata, "firmware", "FWVersion") ?? device.FirmwareVersion;

        foreach (var (key, value) in metadata.Where(kv => !string.IsNullOrWhiteSpace(kv.Key)))
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            var option = device.Options.FirstOrDefault(o => o.Key == key);
            if (option is null)
            {
                device.Options.Add(new DeviceOption
                {
                    Key = key,
                    Value = value,
                    UpdatedUtc = now
                });
            }
            else
            {
                option.Value = value;
                option.UpdatedUtc = now;
            }
        }

        db.DeviceHeartbeats.Add(new DeviceHeartbeat
        {
            Device = device,
            SeenAtUtc = now,
            IpAddress = ipAddress,
            Source = source,
            PayloadSummary = payloadSummary
        });

        await db.SaveChangesAsync(cancellationToken);
        return device;
    }

    public async Task MarkOfflineStaleDevicesAsync(TimeSpan staleWindow, CancellationToken cancellationToken = default)
    {
        var threshold = DateTime.UtcNow.Subtract(staleWindow);
        var staleDevices = await db.Devices
            .Where(d => d.IsOnline && d.LastSeenUtc < threshold)
            .ToListAsync(cancellationToken);

        foreach (var device in staleDevices)
        {
            device.IsOnline = false;
            device.UpdatedUtc = DateTime.UtcNow;
        }

        if (staleDevices.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static string? GetMetadataValue(IDictionary<string, string?> metadata, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (metadata.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }
}
