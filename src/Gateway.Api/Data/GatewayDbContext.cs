using Gateway.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Api.Data;

public sealed class GatewayDbContext : DbContext
{
    public GatewayDbContext(DbContextOptions<GatewayDbContext> options)
        : base(options)
    {
    }

    public DbSet<IntegrationEvent> IntegrationEvents => Set<IntegrationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IntegrationEvent>(entity => {
        entity.ToTable("IntegrationEvents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedNever();
        entity.Property(e => e.EventId).IsRequired().HasMaxLength(128);
        entity.Property(e => e.SourceSystem).IsRequired().HasMaxLength(100);
        entity.Property(e => e.EventType).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Payload).IsRequired();
        entity.HasIndex(e => e.EventId).IsUnique();
        });
    }
}
