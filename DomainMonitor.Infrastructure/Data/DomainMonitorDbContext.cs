using DomainMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DomainMonitor.Infrastructure.Data;

public class DomainMonitorDbContext : DbContext
{
    public DomainMonitorDbContext(DbContextOptions<DomainMonitorDbContext> options)
        : base(options)
    {
    }

    public DbSet<MonitoredDomain> MonitoredDomains { get; set; } = null!;
    public DbSet<CheckLog> CheckLogs { get; set; } = null!;
    public DbSet<JobSetting> JobSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MonitoredDomain>(entity =>
        {
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(x => x.Name)
                .IsUnique();
        });

        modelBuilder.Entity<CheckLog>(entity =>
        {
            entity.Property(x => x.CheckType)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(x => x.MonitoredDomain)
                .WithMany()
                .HasForeignKey(x => x.MonitoredDomainId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}