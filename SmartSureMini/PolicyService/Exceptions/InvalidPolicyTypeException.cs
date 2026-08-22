namespace PolicyService.Exceptions;

public class InvalidPolicyTypeException(string policyType) : Exception($"Policy type '{policyType}' is invalid.")
{
    public string PolicyType { get; } = policyType;
}
