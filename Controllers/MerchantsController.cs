using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BankingSystem.Domain.Dtos;

namespace BankingSystem.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class MerchantsController : ControllerBase
    {
        private readonly IMerchantService _merchantService;
        private readonly ILogger<MerchantsController> _logger;

        public MerchantsController(IMerchantService merchantService, ILogger<MerchantsController> logger)
        {
            _merchantService = merchantService;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult CreateMerchant([FromBody] MerchantCreateDto dto)
        {
            _logger.LogInformation("CreateMerchant endpoint invoked.");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for merchant creation.");
                return BadRequest(ModelState);
            }

            try
            {
                var result = _merchantService.Create(dto);
                _logger.LogInformation("Merchant created successfully: {Username}", result.Username);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Merchant creation failed: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetMerchants()
        {
            _logger.LogInformation("GetMerchants endpoint invoked.");

            var result = _merchantService.GetAll();
            _logger.LogInformation("Retrieved {Count} merchants.", result.Count);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetMerchantById(int id)
        {
            _logger.LogInformation("GetMerchantById endpoint invoked with ID: {Id}", id);

            try
            {
                var result = _merchantService.GetById(id);
                _logger.LogInformation("Merchant retrieved: {Username}", result.Username);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Merchant retrieval failed: {Message}", ex.Message);
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMerchant(int id, [FromBody] MerchantCreateDto dto)
        {
            _logger.LogInformation("UpdateMerchant endpoint invoked for ID: {Id}", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for merchant update.");
                return BadRequest(ModelState);
            }

            try
            {
                var result = _merchantService.Update(id, dto);
                _logger.LogInformation("Merchant updated successfully: {Username}", result.Username);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Merchant update failed: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMerchant(int id, [FromQuery] bool forceDelete = false)
        {
            _logger.LogInformation("DeleteMerchant endpoint invoked for ID: {Id}, forceDelete: {Force}", id, forceDelete);

            try
            {
                _merchantService.Delete(id, forceDelete);
                _logger.LogInformation("Merchant with ID {Id} deleted successfully.", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Merchant deletion failed: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}