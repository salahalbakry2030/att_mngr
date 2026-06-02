using AttMngr.Web.Models.Entities;
using AttMngr.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync())
        {
            return;
        }

        var users = new List<AttendanceUser>
        {
            new()
            {
                Pin = "1001",
                Name = "Demo User 1",
                Privilege = 0,
                Group = "1",
                TimeZone = "1"
            },
            new()
            {
                Pin = "1002",
                Name = "Demo User 2",
                Privilege = 0,
                Group = "1",
                TimeZone = "1"
            }
        };

        db.Users.AddRange(users);
        await db.SaveChangesAsync();

        db.BiometricTemplates.Add(new BiometricTemplate
        {
            AttendanceUserId = users[0].Id,
            Type = BiometricType.Finger,
            Format = BiometricFormat.BioData,
            Position = 1,
            TemplateData = "DEMO_BIODATA_TEMPLATE"
        });

        db.Devices.Add(new Device
        {
            SerialNumber = "DEMO-DEVICE-001",
            DeviceName = "Demo Terminal",
            Platform = "ZMM220",
            FirmwareVersion = "1.0.0",
            IsOnline = false,
            LastSeenUtc = DateTime.UtcNow.AddHours(-2)
        });

        await db.SaveChangesAsync();
        logger.LogInformation("Database initialized with demo data.");
    }
}
