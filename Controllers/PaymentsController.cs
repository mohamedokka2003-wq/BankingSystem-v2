using BankingSystem.Application.Services;
using BankingSystem.Domain.Dtos;
using BankingSystem.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BankingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IMerchantService _merchantService;
        private readonly ITokenService _tokenService;
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(
            IMerchantService merchantService,
            ITokenService tokenService,
            IPaymentService paymentService,
            ILogger<PaymentsController> logger)
        {
            _merchantService = merchantService;
            _tokenService = tokenService;
            _paymentService = paymentService;
            _logger = logger;
        }

        [Authorize(Roles = "Merchant")]
        [HttpPost]
        public IActionResult CreatePayment([FromBody] PaymentCreateDto dto)
        {
            _logger.LogInformation("CreatePayment endpoint invoked.");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for payment creation.");
                return BadRequest(ModelState);
            }
            //User=>that use httpcontext to get the user info from the token
            var merchant = _merchantService.GetAuthenticatedMerchant(User);
            if (merchant == null)
            {
                _logger.LogWarning("Unauthorized access: merchant not found.");
                return Unauthorized("Invalid merchant.");
            }

            var payment = _paymentService.Create(merchant, dto);
            _logger.LogInformation("Payment created successfully. Redirecting to GetPaymentById.");
            return CreatedAtAction(nameof(GetPaymentById), new { id = payment.Id }, payment);
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetPayments()
        {
            _logger.LogInformation("GetPayments endpoint invoked.");

            var role = _tokenService.GetClaim(User, ClaimTypes.Role);
            var merchant = role == "Merchant" ? _merchantService.GetAuthenticatedMerchant(User) : null;

            var payments = _paymentService.GetAll(merchant);
            _logger.LogInformation("Returning {Count} payments.", payments.Count);
            return Ok(payments);
        }

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetPaymentById(int id)
        {
            _logger.LogInformation("GetPaymentById endpoint invoked with ID: {Id}", id);

            var role = _tokenService.GetClaim(User, ClaimTypes.Role);
            var merchant = role == "Merchant" ? _merchantService.GetAuthenticatedMerchant(User) : null;

            var dto = _paymentService.GetById(id, merchant);
            if (dto == null)
            {
                _logger.LogWarning("Access denied or payment not found for ID {Id}.", id);
                return Forbid("You can only view your own payments.");
            }

            _logger.LogInformation("Returning payment ID {Id}.", id);
            return Ok(dto);
        }
    }
}
