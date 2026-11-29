using FSWeatherMonitor.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FSWeatherMonitor.Data;

public class FSWeatherMonitorDbContext : DbContext
{
    public DbSet<WeatherDataPoint> WeatherDataPoints { get; set; } = null!;

    public FSWeatherMonitorDbContext()
    {
    }

    public FSWeatherMonitorDbContext(DbContextOptions<FSWeatherMonitorDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;"
                + "Database=FailSafeWeatherMonitor;"
                + "Trusted_Connection=True;"
                + "TrustServerCertificate=True;"
            );
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<WeatherDataPoint>();

        entity.Property(p => p.StationName)
            .IsRequired()
            .HasMaxLength(100);

        entity.Property(p => p.Timestamp)
            .HasColumnType("datetime2(0)");

        entity.Property(p => p.Temperature)
            .HasPrecision(6, 3);

        entity.Property(p => p.Humidity)
            .HasPrecision(5, 2);

        entity.Property(p => p.DataSource)
            .IsRequired()
            .HasMaxLength(20);

        entity.HasIndex(p => new { p.StationName, p.Timestamp })
            .IsUnique();
    }
}
