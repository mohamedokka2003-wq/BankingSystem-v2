using Microsoft.EntityFrameworkCore;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Infrastructure.Data;

public class BankingContext : DbContext
{
    public BankingContext(DbContextOptions<BankingContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      //  modelBuilder.Entity<CheckingAccount>().HasBaseType<Account>();
     //   modelBuilder.Entity<SavingsAccount>().HasBaseType<Account>();

        // Merchant > Payments
        modelBuilder.Entity<Merchant>()
            .HasMany(m => m.Payments)
            .WithOne(p => p.Merchant)
            .HasForeignKey(p => p.MerchantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Payment > Transactions
        modelBuilder.Entity<Payment>()
            .HasMany(p => p.Transactions)
            .WithOne(t => t.Payment)
            .HasForeignKey(t => t.PaymentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}