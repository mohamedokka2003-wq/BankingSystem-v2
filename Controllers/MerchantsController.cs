using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Dtos;
using System.Linq;

namespace BankingSystem.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class MerchantsController : ControllerBase
    {
        private readonly BankingContext _context;

        public MerchantsController(BankingContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateMerchant([FromBody] MerchantCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _context.Merchants.FirstOrDefault(m => m.Username == dto.Username);
            if (existing != null)
                return BadRequest("Username already exists.");

            var merchant = new Merchant
            {
                Username = dto.Username,
                Password = dto.Password,
                Name = dto.Name,
                Email = dto.Email
            };

            _context.Merchants.Add(merchant);
            _context.SaveChanges();
            return Ok(merchant);
        }

        [HttpGet]
        public IActionResult GetMerchants()
        {
            var merchants = _context.Merchants
                .Select(m => new MerchantReadDto
                {
                    Id = m.Id,
                    Username = m.Username,
                    Name = m.Name,
                    Email = m.Email
                }).ToList();

            return Ok(merchants);
        }

        [HttpGet("{id}")]
        public IActionResult GetMerchantById(int id)
        {
            var merchant = _context.Merchants.Find(id);
            if (merchant == null)
                return NotFound($"Merchant with ID {id} not found.");

            var dto = new MerchantReadDto
            {
                Id = merchant.Id,
                Username = merchant.Username,
                Name = merchant.Name,
                Email = merchant.Email
            };

            return Ok(dto);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMerchant(int id, [FromBody] MerchantCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingMerchant = _context.Merchants.Find(id);
            if (existingMerchant == null)
                return NotFound($"Merchant with ID {id} not found.");

            existingMerchant.Username = dto.Username;
            existingMerchant.Password = dto.Password;
            existingMerchant.Name = dto.Name;
            existingMerchant.Email = dto.Email;

            _context.SaveChanges();
            return Ok(existingMerchant);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMerchant(int id, [FromQuery] bool forceDelete = false)
        {
            var merchant = _context.Merchants.Find(id);
            if (merchant == null)
                return NotFound($"Merchant with ID {id} not found.");

            var payments = _context.Payments.Where(p => p.MerchantId == id).ToList();

            if (payments.Any())
            {
                if (!forceDelete)
                    return BadRequest("This merchant has related payments. To delete everything, set forceDelete=true.");

                var paymentIds = payments.Select(p => p.Id).ToList();
                var transactions = _context.Transactions.Where(t => paymentIds.Contains(t.PaymentId)).ToList();

                _context.Transactions.RemoveRange(transactions);
                _context.Payments.RemoveRange(payments);
            }

            _context.Merchants.Remove(merchant);
            _context.SaveChanges();
            return NoContent();
        }
    }
}