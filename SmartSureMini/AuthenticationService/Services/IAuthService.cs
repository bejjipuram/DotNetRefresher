using AuthenticationService.DTOs;
using AuthenticationService.Models;

namespace AuthenticationService.Services;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<LoginResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task LogoutAsync(int userId, CancellationToken cancellationToken = default);
    Task<UserResponse> GetCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UserResponse>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserResponse> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserResponse> UpdateRoleAsync(int id, UserRole role, CancellationToken cancellationToken = default);
}
