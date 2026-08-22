using AuthenticationService.Models;

namespace AuthenticationService.Services;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int GetAccessTokenExpirySeconds();
}
