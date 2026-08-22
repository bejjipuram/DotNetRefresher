using PolicyService.Models;

namespace PolicyService.Repositories;

public interface IPolicyRepository
{
    Task AddAsync(Policy policy, CancellationToken cancellationToken = default);
    Task<Policy?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Policy>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Policy>> GetByTypeAsync(PolicyType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Policy>> GetByStatusAsync(PolicyStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Policy>> SearchAsync(string keyword, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    void Remove(Policy policy);
}
