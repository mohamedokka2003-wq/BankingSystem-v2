namespace BankingSystem.Domain.Dtos
{
    public class TransactionReadDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
        public int PaymentId { get; set; }
    }
}