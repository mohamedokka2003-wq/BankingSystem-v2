namespace BankingSystem.Domain.Dtos
{
    public class PaymentReadDto
    {
        public int Id { get; set; }
        public int MerchantId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
    }
}