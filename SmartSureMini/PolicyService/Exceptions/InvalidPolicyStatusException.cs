namespace PolicyService.Exceptions;

public class InvalidPolicyStatusException(string status) : Exception($"Policy status '{status}' is invalid.")
{
    public string Status { get; } = status;
}
