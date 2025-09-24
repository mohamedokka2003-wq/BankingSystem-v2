using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Dtos
{
    public class TransactionCreateDto
    {
        [Required(ErrorMessage = "Transaction type is required.")]
        public string Type { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Amount must be at least 1.")]

        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment ID is required.")]
        public int PaymentId { get; set; }
    }
}