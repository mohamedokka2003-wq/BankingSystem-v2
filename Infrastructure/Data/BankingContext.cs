using Microsoft.EntityFrameworkCore;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Infrastructure.Data;

public class BankingContext : DbContext
{
    public BankingContext(DbContextOptions<BankingContext> options) : base(options) {}

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CheckingAccount>().HasBaseType<Account>();
        modelBuilder.Entity<SavingsAccount>().HasBaseType<Account>();
    }
}