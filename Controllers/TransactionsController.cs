using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BankingSystem.Domain.Dtos;
using BankingSystem.Infrastructure.Services;

namespace BankingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IMerchantService _merchantService;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(
            ITransactionService transactionService,
            IMerchantService merchantService,
            ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService;
            _merchantService = merchantService;
            _logger = logger;
        }

        [Authorize(Roles = "Merchant")]
        [HttpPost]
        public IActionResult CreateTransaction([FromBody] TransactionCreateDto dto)
        {
            _logger.LogInformation("CreateTransaction endpoint invoked.");



            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for payment creation.");
                return BadRequest(ModelState);
            }

            var merchant = _merchantService.GetAuthenticatedMerchant(User);
            if (merchant == null)
            {
                _logger.LogWarning("Merchant not found in token.");
                return Unauthorized("Invalid token.");
            }
           
            var transaction = _transactionService.CreateTransaction(merchant, dto);
            if (transaction == null)
            {
                _logger.LogWarning("Refund transaction creation failed.");
                return BadRequest("Refund transaction creation failed. Check your data or permissions.");
            }

            return CreatedAtAction(nameof(GetTransactionById), new { id = transaction.Id }, transaction);
        }

        [Authorize(Roles = "Merchant")]
        [HttpGet]
        public IActionResult GetMyTransactions()
        {
            _logger.LogInformation("GetMyTransactions endpoint invoked.");

            var merchant = _merchantService.GetAuthenticatedMerchant(User);
            if (merchant == null)
            {
                _logger.LogWarning("Merchant not found in token.");
                return Unauthorized("Invalid token.");
            }

            var transactions = _transactionService.GetAllTransactions(merchant);
            return Ok(transactions);
        }

        [Authorize(Roles = "Merchant")]
        [HttpGet("{id}")]
        public IActionResult GetTransactionById(int id)
        {
            _logger.LogInformation("GetTransactionById endpoint invoked with ID: {Id}", id);

            var merchant = _merchantService.GetAuthenticatedMerchant(User);
            if (merchant == null)
            {
                _logger.LogWarning("Merchant not found in token.");
                return Unauthorized("Invalid token.");
            }

            var dto = _transactionService.GetTransactionById(id, merchant);
            if (dto == null)
            {
                _logger.LogWarning("Refund transaction not found or access denied.");
                return NotFound("Refund transaction not found or access denied.");
            }

            return Ok(dto);
        }
    }
}
