using Microsoft.EntityFrameworkCore;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;
using Time2Pay.Shared.Utils;

namespace Time2Pay.DAL;

public sealed class Time2PayDbContext(DbContextOptions<Time2PayDbContext> options) : DbContext(options)
{
    public DbSet<Employment> Employments { get; set; }
    public DbSet<WorkDay> WorkDays { get; set; }
    public DbSet<CompensationRate> CompensationRates { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Constants.ApplicationSchema);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Time2PayDbContext).Assembly);

        modelBuilder.HasPostgresExtension(SqlHelpers.BtreeGist);
    }
}
