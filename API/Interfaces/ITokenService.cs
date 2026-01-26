using API.Entities;

namespace API.interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(AppUser user);

    string GenerateRefreshToken();
}