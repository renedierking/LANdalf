using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Net;
using System.Net.NetworkInformation;

namespace API.Data {
    public class AppDbContext : DbContext {
        public DbSet<PcDevice> PcDevices => Set<PcDevice>();
        public DbSet<WakeSchedule> WakeSchedules => Set<WakeSchedule>();
        public DbSet<DeviceEvent> DeviceEvents => Set<DeviceEvent>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // SQLite stores no DateTimeKind. All timestamps are UTC, so mark them as such;
        // otherwise the JSON has no "Z" and browsers read them as local time.
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) {
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<PcDevice>()
                .Property(p => p.MacAddress)
                .HasConversion(
                    mac => mac.ToString(),                    // DB: "AABBCCDDEEFF"
                    value => PhysicalAddress.Parse(value)     // Domain
                );

            modelBuilder.Entity<PcDevice>()
                .Property(p => p.IpAddress)
                .HasConversion(
                    ip => ip != null ? ip.ToString() : null,               // DB: "192.168.1.10"
                    value => value != null ? IPAddress.Parse(value) : null // Domain
                );

            modelBuilder.Entity<PcDevice>()
                .Property(p => p.BroadcastAddress)
                .HasConversion(
                    ip => ip != null ? ip.ToString() : null,               // DB: "192.168.1.255"
                    value => value != null ? IPAddress.Parse(value) : null // Domain
                );

            // Configure WakeSchedule
            modelBuilder.Entity<WakeSchedule>()
                .HasOne(ws => ws.PcDevice)
                .WithMany()
                .HasForeignKey(ws => ws.PcDeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WakeSchedule>()
                .Property(ws => ws.ScheduledTime)
                .HasConversion(
                    time => time.ToString("HH:mm"),              // DB: "07:30"
                    value => TimeOnly.Parse(value)               // Domain
                );

            // Configure DeviceEvent
            modelBuilder.Entity<DeviceEvent>()
                .HasOne(de => de.PcDevice)
                .WithMany()
                .HasForeignKey(de => de.PcDeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeviceEvent>()
                .HasIndex(de => new { de.PcDeviceId, de.Timestamp });
        }

        private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
            value => value,
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
