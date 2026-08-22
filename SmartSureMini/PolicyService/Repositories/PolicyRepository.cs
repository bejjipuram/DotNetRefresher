using Microsoft.EntityFrameworkCore;
using PolicyService.Data;
using PolicyService.Models;

namespace PolicyService.Repositories;

public class PolicyRepository(PolicyDbContext dbContext) : IPolicyRepository
{
    public async Task AddAsync(Policy policy, CancellationToken cancellationToken = default)
    {
        await dbContext.Policies.AddAsync(policy, cancellationToken);
    }

    public Task<Policy?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return dbContext.Policies.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default)
    {
        return dbContext.Policies.FirstOrDefaultAsync(x => x.PolicyNumber == policyNumber, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Policy>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Policies
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Policy>> GetByTypeAsync(PolicyType type, CancellationToken cancellationToken = default)
    {
        return await dbContext.Policies
            .Where(x => x.PolicyType == type)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Policy>> GetByStatusAsync(PolicyStatus status, CancellationToken cancellationToken = default)
    {
        return await dbContext.Policies
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Policy>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
    {
        keyword = keyword.Trim().ToLowerInvariant();

        return await dbContext.Policies
            .Where(x => x.PolicyNumber.ToLower().Contains(keyword)
                        || x.PolicyType.ToString().ToLower().Contains(keyword)
                        || x.Status.ToString().ToLower().Contains(keyword))
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public void Remove(Policy policy)
    {
        dbContext.Policies.Remove(policy);
    }
}
