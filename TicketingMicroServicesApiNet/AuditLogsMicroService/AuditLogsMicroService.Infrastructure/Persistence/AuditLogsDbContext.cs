using Microsoft.EntityFrameworkCore;
using AuditLogsMicroService.Domain.Entities;

namespace AuditLogsMicroService.Infrastructure.Persistence;

public class AuditLogsDbContext : DbContext
{
    public AuditLogsDbContext(DbContextOptions<AuditLogsDbContext> options) : base(options)
    {
    }

    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuditLogsDbContext).Assembly);
    }
}
