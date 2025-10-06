using BankingSystem.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class Merchant
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}