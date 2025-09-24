using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BankingSystem.Infrastructure.Data;
using BankingSystem.Domain.Dtos;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly BankingContext _context;

    public AuthController(BankingContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _context.Merchants.FirstOrDefault(m =>
            m.Username == request.Username && m.Password == request.Password);

        if (user == null)
            return Unauthorized();

        var role = user.Username.ToLower() == "admin" ? "Admin" : "Merchant";

        var claims = new[]
        {
            new Claim("name", user.Username),
            new Claim("role", role) // ✅ استخدم "role" بدل ClaimTypes.Role
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey1234567890!@#LONGKEY2025"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "BankingSystem",
            audience: "BankingSystemUsers",
            claims: claims,
            expires: DateTime.Now.AddMinutes(10),
            signingCredentials: creds);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token)
        });
    }
}