//using System;
//using System.Collections.Generic;

//namespace BankingSystem.Models;

//public partial class Payment
//{
//    public int Id { get; set; }

//    public int MerchantId { get; set; }

//    public decimal Amount { get; set; }

//    public DateTime? PaymentDate { get; set; }

//    public string? PaymentMethod { get; set; }

//    public string? Status { get; set; }

//    public virtual Merchant Merchant { get; set; } = null!;

//    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
//}
