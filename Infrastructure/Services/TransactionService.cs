using BankingSystem.Domain.Dtos;
using BankingSystem.Domain.Entities;
using BankingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BankingSystem.Infrastructure.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly BankingContext _context;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(BankingContext context, ILogger<TransactionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Transaction? CreateTransaction(Merchant merchant, TransactionCreateDto dto)
        {
            _logger.LogInformation("Creating refund transaction for merchant ID {MerchantId}", merchant.Id);


            var payment = _context.Payments.FirstOrDefault(p => p.Id == dto.PaymentId && p.MerchantId == merchant.Id);
            if (payment == null)
            {
                _logger.LogWarning("Payment ID {PaymentId} not found or not owned by merchant ID {MerchantId}.", dto.PaymentId, merchant.Id);
                return null;
            }

            var type = dto.Type?.ToLower();
            if (type != "refund")
            {
                _logger.LogWarning("Only 'refund' transactions are supported. Received: {Type}", dto.Type);
                return null;
            }

            var totalRefunded = _context.Transactions
                .Where(t => t.PaymentId == dto.PaymentId && t.Type.ToLower() == "refund")
                .Sum(t => t.Amount);

            var remaining = payment.Amount - totalRefunded;
            if (dto.Amount > remaining)
            {
                _logger.LogWarning("Refund amount {Amount} exceeds remaining balance {Remaining} for payment ID {PaymentId}.", dto.Amount, remaining, dto.PaymentId);
                return null;
            }

            payment.Amount -= dto.Amount;
            _context.Payments.Update(payment);
            _logger.LogInformation("Payment ID {PaymentId} updated after refund of {Amount}.", dto.PaymentId, dto.Amount);

            var transaction = new Transaction
            {
                Type = "refund",
                Amount = dto.Amount,
                PaymentId = dto.PaymentId,
                Timestamp = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            _logger.LogInformation("Refund transaction created: Amount={Amount}, PaymentId={PaymentId}", dto.Amount, dto.PaymentId);
            return transaction;
        }

        public List<TransactionReadDto> GetAllTransactions(Merchant merchant)
        {
            _logger.LogInformation("Fetching refund transactions for merchant ID {MerchantId}", merchant.Id);

            var transactions = _context.Transactions
                .Where(t => _context.Payments.Any(p => p.Id == t.PaymentId && p.MerchantId == merchant.Id))
                .Select(t => new TransactionReadDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Timestamp = t.Timestamp,
                    PaymentId = t.PaymentId
                })
                .ToList();

            _logger.LogInformation("Retrieved {Count} refund transactions.", transactions.Count);
            return transactions;
        }

        public TransactionReadDto? GetTransactionById(int id, Merchant merchant)
        {
            _logger.LogInformation("Fetching transaction ID {Id} for merchant ID {MerchantId}", id, merchant.Id);

            var transaction = _context.Transactions.Find(id);
            if (transaction == null)
            {
                _logger.LogWarning("Transaction ID {Id} not found.", id);
                return null;
            }

            var payment = _context.Payments.FirstOrDefault(p => p.Id == transaction.PaymentId && p.MerchantId == merchant.Id);
            if (payment == null)
            {
                _logger.LogWarning("Transaction ID {Id} not accessible by merchant ID {MerchantId}.", id, merchant.Id);
                return null;
            }

            _logger.LogInformation("Transaction ID {Id} retrieved successfully.", id);

            return new TransactionReadDto
            {
                Id = transaction.Id,
                Type = transaction.Type,
                Amount = transaction.Amount,
                Timestamp = transaction.Timestamp,
                PaymentId = transaction.PaymentId
            };
        }
    }
}
