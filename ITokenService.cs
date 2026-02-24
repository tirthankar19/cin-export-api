using System.Security.Claims;

namespace cin_export_api.Services
{
    public interface ITokenService
    {
        string GenerateToken(string clientId, string scope);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
