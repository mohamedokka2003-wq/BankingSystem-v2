using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }

       
        public int MerchantId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

      
        public string PaymentMethod { get; set; }

      
        public string Status { get; set; }

        public Merchant Merchant { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}