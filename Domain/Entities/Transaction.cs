using System;
using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Entities
{
    public class Transaction
    {
        public int Id { get; set; }

        public string Type { get; set; }

        public decimal Amount { get; set; }

        public int PaymentId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        public Payment Payment { get; set; }
    }
}