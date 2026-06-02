using AttMngr.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttMngr.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceHeartbeat> DeviceHeartbeats => Set<DeviceHeartbeat>();
    public DbSet<DeviceOption> DeviceOptions => Set<DeviceOption>();
    public DbSet<AttendanceUser> Users => Set<AttendanceUser>();
    public DbSet<BiometricTemplate> BiometricTemplates => Set<BiometricTemplate>();
    public DbSet<DeviceCommand> DeviceCommands => Set<DeviceCommand>();
    public DbSet<CommandLog> CommandLogs => Set<CommandLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasIndex(d => d.SerialNumber).IsUnique();
            entity.Property(d => d.SerialNumber).HasMaxLength(128);
            entity.Property(d => d.DeviceName).HasMaxLength(128);
            entity.Property(d => d.Platform).HasMaxLength(128);
            entity.Property(d => d.FirmwareVersion).HasMaxLength(128);
            entity.Property(d => d.IpAddress).HasMaxLength(64);
        });

        modelBuilder.Entity<DeviceHeartbeat>(entity =>
        {
            entity.Property(h => h.Source).HasMaxLength(64);
            entity.HasOne(h => h.Device)
                .WithMany(d => d.Heartbeats)
                .HasForeignKey(h => h.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DeviceOption>(entity =>
        {
            entity.Property(o => o.Key).HasMaxLength(100);
            entity.Property(o => o.Value).HasMaxLength(500);
            entity.HasIndex(o => new { o.DeviceId, o.Key }).IsUnique();
            entity.HasOne(o => o.Device)
                .WithMany(d => d.Options)
                .HasForeignKey(o => o.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AttendanceUser>(entity =>
        {
            entity.HasIndex(u => u.Pin).IsUnique();
            entity.Property(u => u.Pin).HasMaxLength(64);
            entity.Property(u => u.Name).HasMaxLength(128);
            entity.Property(u => u.Password).HasMaxLength(64);
            entity.Property(u => u.CardNumber).HasMaxLength(128);
            entity.Property(u => u.Group).HasMaxLength(64);
            entity.Property(u => u.TimeZone).HasMaxLength(32);
        });

        modelBuilder.Entity<BiometricTemplate>(entity =>
        {
            entity.HasOne(t => t.AttendanceUser)
                .WithMany(u => u.BiometricTemplates)
                .HasForeignKey(t => t.AttendanceUserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(t => new { t.AttendanceUserId, t.Format, t.Type, t.Position });
        });

        modelBuilder.Entity<DeviceCommand>(entity =>
        {
            entity.HasOne(c => c.Device)
                .WithMany(d => d.Commands)
                .HasForeignKey(c => c.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(c => new { c.DeviceId, c.Status, c.QueuedAtUtc });
        });

        modelBuilder.Entity<CommandLog>(entity =>
        {
            entity.HasOne(c => c.Device)
                .WithMany(d => d.CommandLogs)
                .HasForeignKey(c => c.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.DeviceCommand)
                .WithMany()
                .HasForeignKey(c => c.DeviceCommandId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
