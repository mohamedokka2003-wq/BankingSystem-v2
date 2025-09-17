namespace BankingSystem.Domain.Entities;

public class SavingsAccount : Account
{
    public decimal InterestRate { get; set; } = 0.02m;
}