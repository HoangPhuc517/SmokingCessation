using SmokingCessation.Domain.Entities;
using System.Security.Claims;

namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IJwtTokenService
	{
		Task<string> GenerateJwtToken(User user);
		Task<string> GenerateRefreshToken(User user);
		ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
	}
}
