using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly BankingContext _context;

        public PaymentsController(BankingContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Merchant")]
        [HttpPost]
        public IActionResult CreatePayment([FromBody] PaymentCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User.FindFirst("name")?.Value?.ToLower();
            if (string.IsNullOrEmpty(username))
                return Unauthorized("Invalid token: missing merchant name.");

            var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
            if (merchant == null)
                return Unauthorized("Merchant not found.");

            var payment = new Payment
            {
                MerchantId = merchant.Id, // السيرفر يربط الدفع بالتاجر تلقائيًا
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                Status = dto.Status,
                PaymentDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetPaymentById), new { id = payment.Id }, payment);
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetPayments()
        {
            var username = User.FindFirst("name")?.Value?.ToLower();
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            IQueryable<Payment> query = _context.Payments;

            if (role == "Merchant")
            {
                if (string.IsNullOrEmpty(username))
                    return Unauthorized("Invalid token: missing merchant name.");

                var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
                if (merchant == null)
                    return Unauthorized("Merchant not found.");

                query = query.Where(p => p.MerchantId == merchant.Id);
            }

            var payments = query
                .Select(p => new PaymentReadDto
                {
                    Id = p.Id,
                    MerchantId = p.MerchantId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    Status = p.Status
                }).ToList();

            return Ok(payments);
        }

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetPaymentById(int id)
        {
            var payment = _context.Payments.Find(id);
            if (payment == null)
                return NotFound($"Payment with ID {id} not found.");

            var username = User.FindFirst("name")?.Value?.ToLower();
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Merchant")
            {
                if (string.IsNullOrEmpty(username))
                    return Unauthorized("Invalid token: missing merchant name.");

                var merchant = _context.Merchants.FirstOrDefault(m => m.Username.ToLower() == username);
                if (merchant == null || payment.MerchantId != merchant.Id)
                    return Forbid("You can only view your own payments.");
            }

            var dto = new PaymentReadDto
            {
                Id = payment.Id,
                MerchantId = payment.MerchantId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status
            };

            return Ok(dto);
        }
    }
}