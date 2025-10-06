using BankingSystem.Controllers; 
using BankingSystem.Domain.Dtos;
using BankingSystem.Domain.Entities;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using Xunit;

namespace BankingSystem.Tests.Controllers
{
    public class AuthControllerTests
    {
        private AuthController GetAuthControllerWithContext()
        {
            var options = new DbContextOptionsBuilder<BankingContext>()
                .UseInMemoryDatabase(databaseName: "AuthTestDb")
                .Options;

            var context = new BankingContext(options);

            // إضافة Merchant لاختبار تسجيل الدخول
            context.Merchants.Add(new Merchant
            {
                Username = "merchant1",
                Password = "pass123",
                Name = "Test Merchant",
                Email = "test@example.com"
            });

            // إضافة Admin لاختبار تسجيل الدخول
            context.Admins.Add(new Admin
            {
                Username = "admin1",
                Password = "adminpass",
               
            });

            context.SaveChanges();

            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
            var logger = loggerFactory.CreateLogger<AuthController>();

            var tokenService = new TokenService(); // تأكد إنك عامل كلاس اسمه TokenService بيطبق ITokenService

            return new AuthController(context, logger, tokenService);
        }

        [Fact]
        public void Login_WithValidMerchantCredentials_ShouldReturnJwtToken()
        {
            var controller = GetAuthControllerWithContext();

            var loginDto = new LoginRequest
            {
                Username = "merchant1",
                Password = "pass123"
            };

            var result = controller.Login(loginDto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var token = okResult.Value?.GetType().GetProperty("token")?.GetValue(okResult.Value)?.ToString();

            Assert.False(string.IsNullOrEmpty(token));
            Assert.Contains(".", token); // JWT tokens have 2 dots
        }

        [Fact]
        public void Login_WithValidAdminCredentials_ShouldReturnJwtToken()
        {
            var controller = GetAuthControllerWithContext();

            var loginDto = new LoginRequest
            {
                Username = "admin1",
                Password = "adminpass"
            };

            var result = controller.Login(loginDto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var token = okResult.Value?.GetType().GetProperty("token")?.GetValue(okResult.Value)?.ToString();

            Assert.False(string.IsNullOrEmpty(token));
            Assert.Contains(".", token);
        }

        [Fact]
        public void Login_WithInvalidCredentials_ShouldReturnUnauthorized()
        {
            var controller = GetAuthControllerWithContext();

            var loginDto = new LoginRequest
            {
                Username = "wronguser",
                Password = "wrongpass"
            };

            var result = controller.Login(loginDto);

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public void Login_ShouldIncludeCorrectClaimsInToken()
        {
            var controller = GetAuthControllerWithContext();

            var loginDto = new LoginRequest
            {
                Username = "merchant1",
                Password = "pass123"
            };

            var result = controller.Login(loginDto) as OkObjectResult;
            var token = result?.Value?.GetType().GetProperty("token")?.GetValue(result.Value)?.ToString();

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.Equal("merchant1", jwt.Claims.First(c => c.Type == "name").Value);
            Assert.Equal("Merchant", jwt.Claims.First(c => c.Type == "role").Value);
        }
    }
}