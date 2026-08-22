using PolicyService.DTOs;
using PolicyService.Exceptions;
using PolicyService.Models;
using PolicyService.Repositories;

namespace PolicyService.Services;

public class PolicyService(IPolicyRepository policyRepository) : IPolicyService
{
    public async Task<PolicyResponse> CreateAsync(int userId, CreatePolicyRequest request, CancellationToken cancellationToken = default)
    {
        var policyNumber = request.PolicyNumber.Trim().ToUpperInvariant();
        var existingPolicy = await policyRepository.GetByPolicyNumberAsync(policyNumber, cancellationToken);
        if (existingPolicy is not null)
        {
            throw new DuplicatePolicyNumberException(policyNumber);
        }

        if (!Enum.TryParse<PolicyType>(request.PolicyType, true, out var policyType))
        {
            throw new InvalidPolicyTypeException(request.PolicyType);
        }

        var policy = new Policy
        {
            PolicyNumber = policyNumber,
            UserId = userId,
            PolicyType = policyType,
            Premium = request.Premium,
            CoverageAmount = request.CoverageAmount,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = PolicyStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await policyRepository.AddAsync(policy, cancellationToken);
        await policyRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(policy);
    }

    public async Task<IReadOnlyCollection<PolicyResponse>> GetByCurrentUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var policies = await policyRepository.GetByUserIdAsync(userId, cancellationToken);
        return policies.Select(ToResponse).ToArray();
    }

    public async Task<PolicyResponse> GetByIdAsync(int id, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var policy = await GetAndAuthorizeAsync(id, currentUserId, isAdmin, cancellationToken);
        return ToResponse(policy);
    }

    public async Task<PolicyResponse> UpdateAsync(int id, int currentUserId, bool isAdmin, UpdatePolicyRequest request, CancellationToken cancellationToken = default)
    {
        var policy = await GetAndAuthorizeAsync(id, currentUserId, isAdmin, cancellationToken);

        if (!Enum.TryParse<PolicyType>(request.PolicyType, true, out var policyType))
        {
            throw new InvalidPolicyTypeException(request.PolicyType);
        }

        policy.PolicyType = policyType;
        policy.Premium = request.Premium;
        policy.CoverageAmount = request.CoverageAmount;
        policy.StartDate = request.StartDate;
        policy.EndDate = request.EndDate;
        policy.UpdatedAt = DateTime.UtcNow;

        await policyRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(policy);
    }

    public async Task DeleteAsync(int id, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var policy = await GetAndAuthorizeAsync(id, currentUserId, isAdmin, cancellationToken);
        policyRepository.Remove(policy);
        await policyRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<PolicyResponse>> GetByTypeAsync(PolicyType type, CancellationToken cancellationToken = default)
    {
        var policies = await policyRepository.GetByTypeAsync(type, cancellationToken);
        return policies.Select(ToResponse).ToArray();
    }

    public async Task<IReadOnlyCollection<PolicyResponse>> GetByStatusAsync(PolicyStatus status, CancellationToken cancellationToken = default)
    {
        var policies = await policyRepository.GetByStatusAsync(status, cancellationToken);
        return policies.Select(ToResponse).ToArray();
    }

    public async Task<IReadOnlyCollection<PolicyResponse>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
    {
        var policies = await policyRepository.SearchAsync(keyword, cancellationToken);
        return policies.Select(ToResponse).ToArray();
    }

    public async Task<IReadOnlyCollection<PolicyResponse>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var policies = await policyRepository.GetByUserIdAsync(userId, cancellationToken);
        return policies.Select(ToResponse).ToArray();
    }

    public async Task<PolicyResponse> ChangeStatusAsync(int id, int currentUserId, bool isAdmin, PolicyStatus status, CancellationToken cancellationToken = default)
    {
        var policy = await GetAndAuthorizeAsync(id, currentUserId, isAdmin, cancellationToken);

        policy.Status = status;
        policy.UpdatedAt = DateTime.UtcNow;

        await policyRepository.SaveChangesAsync(cancellationToken);

        return ToResponse(policy);
    }

    private async Task<Policy> GetAndAuthorizeAsync(int id, int currentUserId, bool isAdmin, CancellationToken cancellationToken)
    {
        var policy = await policyRepository.GetByIdAsync(id, cancellationToken) ?? throw new PolicyNotFoundException(id);

        if (!isAdmin && policy.UserId != currentUserId)
        {
            throw new UnauthorizedPolicyAccessException();
        }

        return policy;
    }

    private static PolicyResponse ToResponse(Policy policy)
    {
        return new PolicyResponse
        {
            Id = policy.Id,
            PolicyNumber = policy.PolicyNumber,
            UserId = policy.UserId,
            PolicyType = policy.PolicyType,
            Premium = policy.Premium,
            CoverageAmount = policy.CoverageAmount,
            StartDate = policy.StartDate,
            EndDate = policy.EndDate,
            Status = policy.Status,
            CreatedAt = policy.CreatedAt,
            UpdatedAt = policy.UpdatedAt
        };
    }
}
