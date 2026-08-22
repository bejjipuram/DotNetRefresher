namespace PolicyService.Exceptions;

public class DuplicatePolicyNumberException(string policyNumber) : Exception($"Policy number '{policyNumber}' already exists.")
{
    public string PolicyNumber { get; } = policyNumber;
}
