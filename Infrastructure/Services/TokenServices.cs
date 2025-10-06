using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace BankingSystem.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly string _secretKey = "SuperSecretKey1234567890!@#LONGKEY2025";


        public string GetClaim(ClaimsPrincipal user, string claimType)
        {
            return user.FindFirst(claimType).Value;
        }

        public string GenerateToken(Claim[] claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "BankingSystem",
                audience: "BankingSystemUsers",
                claims: claims,
                expires: GetExpiration(),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public DateTime GetExpiration()
        {
            return DateTime.Now.AddHours(1);
        }
    }
}