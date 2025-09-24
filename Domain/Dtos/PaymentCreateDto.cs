using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Dtos
{
    public class PaymentCreateDto
    {
       

        [Range(1, double.MaxValue, ErrorMessage = "Amount must be at least 1.")]

        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment method is required.")]
        public string PaymentMethod { get; set; }

        public string Status { get; set; }
    }
}