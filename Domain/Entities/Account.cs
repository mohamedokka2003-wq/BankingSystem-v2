namespace BankingSystem.Domain.Entities;

public abstract class Account
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Type { get; set; } = string.Empty;
    public List<Transaction> Transactions { get; set; } = new();
}