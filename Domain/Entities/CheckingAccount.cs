namespace BankingSystem.Domain.Entities;

public class CheckingAccount : Account
{
    public decimal OverdraftLimit { get; set; } = 500;
}