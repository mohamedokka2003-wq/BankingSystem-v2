using BankingSystem.Domain.Dtos;
using BankingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BankingSystem.Infrastructure.Services
{
    public class MerchantService : IMerchantService
    {
        private readonly BankingContext _context;
        private readonly ILogger<MerchantService> _logger;

        public MerchantService(BankingContext context, ILogger<MerchantService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public Merchant? GetAuthenticatedMerchant(ClaimsPrincipal user)
        {
            var username = user.FindFirst("name")?.Value?.ToLower();
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
        }


        public MerchantReadDto Create(MerchantCreateDto dto)
        {
            var existing = _context.Merchants.FirstOrDefault(m => m.Username == dto.Username);
            if (existing != null)
                throw new Exception("Username already exists.");

            var merchant = new Merchant
            {
                Username = dto.Username,
                Password = dto.Password,
                Name = dto.Name,
                Email = dto.Email
            };

            _context.Merchants.Add(merchant);
            _context.SaveChanges();

            _logger.LogInformation("Merchant created: {Username}", merchant.Username);

            return new MerchantReadDto
            {
                Id = merchant.Id,
                Username = merchant.Username,
                Name = merchant.Name,
                Email = merchant.Email
            };
        }

        public List<MerchantReadDto> GetAll()
        {
            var merchants = _context.Merchants
                .AsNoTracking()
                .Select(m => new MerchantReadDto
                {
                    Id = m.Id,
                    Username = m.Username,
                    Name = m.Name,
                    Email = m.Email
                }).ToList();

            _logger.LogInformation("Retrieved {Count} merchants.", merchants.Count);

            return merchants;
        }

        public MerchantReadDto GetById(int id)
        {
            var merchant = _context.Merchants.Find(id);
            if (merchant == null)
                throw new Exception($"Merchant with ID {id} not found.");

            _logger.LogInformation("Merchant retrieved: {Username}", merchant.Username);

            return new MerchantReadDto
            {
                Id = merchant.Id,
                Username = merchant.Username,
                Name = merchant.Name,
                Email = merchant.Email
            };
        }

        public MerchantReadDto Update(int id, MerchantCreateDto dto)
        {
            var merchant = _context.Merchants.Find(id);
            if (merchant == null)
                throw new Exception($"Merchant with ID {id} not found.");

            merchant.Username = dto.Username;
            merchant.Password = dto.Password;
            merchant.Name = dto.Name;
            merchant.Email = dto.Email;

            _context.SaveChanges();

            _logger.LogInformation("Merchant updated: {Username}", merchant.Username);

            return new MerchantReadDto
            {
                Id = merchant.Id,
                Username = merchant.Username,
                Name = merchant.Name,
                Email = merchant.Email
            };
        }

        public void Delete(int id, bool forceDelete)
        {
            var merchant = _context.Merchants.Find(id);
            if (merchant == null)
                throw new Exception($"Merchant with ID {id} not found.");

            var payments = _context.Payments.Where(p => p.MerchantId == id).ToList();

            if (payments.Any())
            {
                if (!forceDelete)
                    throw new Exception("This merchant has related payments. To delete everything, set forceDelete=true.");

                var paymentIds = payments.Select(p => p.Id).ToList();
                var transactions = _context.Transactions.Where(t => paymentIds.Contains(t.PaymentId)).ToList();

                _context.Transactions.RemoveRange(transactions);
                _context.Payments.RemoveRange(payments);

                _logger.LogInformation("Deleted {TransactionCount} transactions and {PaymentCount} payments for merchant ID {Id}.",
                    transactions.Count, payments.Count, id);
            }

            _context.Merchants.Remove(merchant);
            _context.SaveChanges();

            _logger.LogInformation("Merchant with ID {Id} deleted successfully.", id);
        }
    }
}