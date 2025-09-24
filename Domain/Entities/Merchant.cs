using BankingSystem.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class Merchant
{
    public int Id { get; set; }

    
    public string Username { get; set; }

    
    public string Password { get; set; }

    public string Name { get; set; }
    public string Email { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}