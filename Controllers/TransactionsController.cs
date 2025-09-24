using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Dtos;

namespace BankingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly BankingContext _context;

        public TransactionsController(BankingContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Merchant")]
        [HttpPost]
        public IActionResult CreateTransaction([FromBody] TransactionCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User.FindFirst("name")?.Value?.ToLower();
            if (string.IsNullOrEmpty(username))
                return Unauthorized("Invalid token.");

            var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
            if (merchant == null)
                return Unauthorized("Merchant not found.");

            var payment = _context.Payments.FirstOrDefault(p => p.Id == dto.PaymentId && p.MerchantId == merchant.Id);
            if (payment == null)
                return Forbid("You can only create transactions for your own payments.");

            var type = dto.Type?.ToLower();
            if (type != "refund" && type != "charge")
                return BadRequest("Invalid transaction type. Must be 'refund' or 'charge'.");

            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero.");

            if (type == "refund")
            {
                var totalRefunded = _context.Transactions
                    .Where(t => t.PaymentId == dto.PaymentId && t.Type.ToLower() == "refund")
                    .Sum(t => t.Amount);

                var remaining = payment.Amount - totalRefunded;
                if (dto.Amount > remaining)
                    return BadRequest("Refund amount exceeds remaining payment balance.");

                payment.Amount -= dto.Amount;
                _context.Payments.Update(payment); // ← ده اللي بيخلي الخصم يحصل فعليًا
            }

            var transaction = new Transaction
            {
                Type = dto.Type,
                Amount = dto.Amount,
                PaymentId = dto.PaymentId,
                Timestamp = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetTransactionById), new { id = transaction.Id }, transaction);
        }

        [Authorize(Roles = "Merchant")]
        [HttpGet]
        public IActionResult GetMyTransactions()
        {
            var username = User.FindFirst("name")?.Value?.ToLower();
            if (string.IsNullOrEmpty(username))
                return Unauthorized("Invalid token.");

            var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
            if (merchant == null)
                return Unauthorized("Merchant not found.");

            var transactions = _context.Transactions
                .Where(t => _context.Payments.Any(p => p.Id == t.PaymentId && p.MerchantId == merchant.Id))
                .Select(t => new TransactionReadDto
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    Timestamp = t.Timestamp,
                    PaymentId = t.PaymentId
                }).ToList();

            return Ok(transactions);
        }

        [Authorize(Roles = "Merchant")]
        [HttpGet("{id}")]
        public IActionResult GetTransactionById(int id)
        {
            var username = User.FindFirst("name")?.Value?.ToLower();
            if (string.IsNullOrEmpty(username))
                return Unauthorized("Invalid token.");

            var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
            if (merchant == null)
                return Unauthorized("Merchant not found.");

            var transaction = _context.Transactions.Find(id);
            if (transaction == null)
                return NotFound($"Transaction with ID {id} not found.");

            var payment = _context.Payments.FirstOrDefault(p => p.Id == transaction.PaymentId);
            if (payment == null || payment.MerchantId != merchant.Id)
                return Forbid("You can only view your own transactions.");

            var dto = new TransactionReadDto
            {
                Id = transaction.Id,
                Type = transaction.Type,
                Amount = transaction.Amount,
                Timestamp = transaction.Timestamp,
                PaymentId = transaction.PaymentId
            };

            return Ok(dto);
        }
    }
}