using System;
using System.Security.Claims;

namespace BankingSystem.Infrastructure.Services
{
    public interface ITokenService
    {
        string GenerateToken(Claim[] claims);
        DateTime GetExpiration();
        string? GetClaim(ClaimsPrincipal user, string claimType);

    }
}