using Microsoft.EntityFrameworkCore;
using PolicyService.Models;

namespace PolicyService.Data;

public class PolicyDbContext(DbContextOptions<PolicyDbContext> options) : DbContext(options)
{
    public DbSet<Policy> Policies => Set<Policy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.PolicyNumber).IsUnique();
            entity.Property(x => x.PolicyNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Premium).HasColumnType("decimal(18,2)");
            entity.Property(x => x.CoverageAmount).HasColumnType("decimal(18,2)");
        });
    }
}
