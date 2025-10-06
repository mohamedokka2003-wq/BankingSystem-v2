using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Domain.Dtos;
using BankingSystem.Infrastructure.Services;

namespace BankingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BankingContext _context;
        private readonly ILogger<AuthController> _logger;
        private readonly ITokenService _tokenService;

        public AuthController(
            BankingContext context,
            ILogger<AuthController> logger,
            ITokenService tokenService)
        {
            _context = context;
            _logger = logger;
            _tokenService = tokenService;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("Login endpoint invoked.");

            var admin = _context.Admins.FirstOrDefault(a =>
                a.Username == request.Username && a.Password == request.Password);

            if (admin != null)
            {
                _logger.LogInformation($"Successful admin login for: {admin.Username}");

                var claims = new[]
                {
                  new Claim("name", admin.Username),
                  new Claim("role", "Admin")
              };

                var token = _tokenService.GenerateToken(claims);
                var expiration = _tokenService.GetExpiration();

                return Ok(new { token, expiration });
            }

            var merchant = _context.Merchants.FirstOrDefault(m =>
                m.Username == request.Username && m.Password == request.Password);

            if (merchant != null)
            {
                _logger.LogInformation($"Successful merchant login for: {merchant.Username}");

                var claims = new[]
                {
                  new Claim("name", merchant.Username),
                  new Claim("role", "Merchant")
              };

                var token = _tokenService.GenerateToken(claims);
                var expiration = _tokenService.GetExpiration();

                return Ok(new { token, expiration });
            }

            _logger.LogWarning($"Login failed for user: {request.Username}");
            return Unauthorized();
        }
    }

}