using BankingSystem.Application.Services;
using BankingSystem.Domain.Dtos;
using BankingSystem.Domain.Entities;
using BankingSystem.Infrastructure.Data;

namespace BankingSystem.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly BankingContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(BankingContext context, ILogger<PaymentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Payment Create(Merchant merchant, PaymentCreateDto dto)
        {
            var payment = new Payment
            {
                MerchantId = merchant.Id,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                Status = dto.Status,
                PaymentDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();

            _logger.LogInformation("Payment created for Merchant ID {MerchantId}, Amount: {Amount}", merchant.Id, dto.Amount);
            return payment;
        }

        public List<PaymentReadDto> GetAll(Merchant? merchant)
        {
            var query = _context.Payments.AsQueryable();

            if (merchant != null)
            {
                query = query.Where(p => p.MerchantId == merchant.Id);
                _logger.LogInformation("Filtering payments for Merchant ID {MerchantId}", merchant.Id);
            }
            else
            {
                _logger.LogInformation("Retrieving all payments (Admin access).");
            }

            var payments = query.Select(p => new PaymentReadDto
            {
                Id = p.Id,
                MerchantId = p.MerchantId,
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                Status = p.Status
            }).ToList();

            _logger.LogInformation("Retrieved {Count} payments.", payments.Count);
            return payments;
        }

        public PaymentReadDto? GetById(int id, Merchant? merchant)
        {
            var payment = _context.Payments.Find(id);
            if (payment == null)
            {
                _logger.LogWarning("Payment with ID {Id} not found.", id);
                return null;
            }

            if (merchant != null && payment.MerchantId != merchant.Id)
            {
                _logger.LogWarning("Merchant ID {MerchantId} attempted to access payment ID {Id} not belonging to them.", merchant.Id, id);
                return null;
            }

            _logger.LogInformation("Payment retrieved successfully: ID {Id}", payment.Id);
            return new PaymentReadDto
            {
                Id = payment.Id,
                MerchantId = payment.MerchantId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status
            };
        }
    }
}
