using PolicyService.DTOs;
using PolicyService.Models;

namespace PolicyService.Services;

public interface IPolicyService
{
    Task<PolicyResponse> CreateAsync(int userId, CreatePolicyRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PolicyResponse>> GetByCurrentUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<PolicyResponse> GetByIdAsync(int id, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<PolicyResponse> UpdateAsync(int id, int currentUserId, bool isAdmin, UpdatePolicyRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PolicyResponse>> GetByTypeAsync(PolicyType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PolicyResponse>> GetByStatusAsync(PolicyStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PolicyResponse>> SearchAsync(string keyword, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PolicyResponse>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<PolicyResponse> ChangeStatusAsync(int id, int currentUserId, bool isAdmin, PolicyStatus status, CancellationToken cancellationToken = default);
}
