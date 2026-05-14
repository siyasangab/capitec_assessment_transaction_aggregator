using Microsoft.EntityFrameworkCore;
using TransactionAggregator.Domain.Entities;

namespace TransactionAggregator.Infrastructure.Persistence;

public class TransactionAggregatorDbContext(DbContextOptions<TransactionAggregatorDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<AggregationRun> AggregationRuns => Set<AggregationRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.ExternalId).IsRequired().HasMaxLength(200);
            e.Property(t => t.DataSource).HasConversion<string>();
            e.Property(t => t.Type).HasConversion<string>();
            e.Property(t => t.Category).HasConversion<string>();
            e.Property(t => t.Description).HasMaxLength(500);
            e.Property(t => t.MerchantName).HasMaxLength(200);
            e.OwnsOne(t => t.Amount, m =>
            {
                m.Property(x => x.Amount).HasColumnName("Amount").HasPrecision(18, 2);
                m.Property(x => x.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
            e.HasIndex(t => t.CustomerId);
            e.HasIndex(t => t.TransactionDate);
            e.HasIndex(t => t.Category);
            e.HasIndex(t => new { t.ExternalId, t.DataSource }).IsUnique();
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).IsRequired().HasMaxLength(200);
            e.Property(c => c.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<AggregationRun>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Status).HasConversion<string>();
            e.Property(r => r.ErrorMessage).HasMaxLength(1000);
        });
    }
}
