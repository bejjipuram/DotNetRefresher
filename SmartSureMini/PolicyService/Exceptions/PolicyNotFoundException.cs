namespace PolicyService.Exceptions;

public class PolicyNotFoundException(int policyId) : Exception($"Policy with id {policyId} was not found.")
{
    public int PolicyId { get; } = policyId;
}
