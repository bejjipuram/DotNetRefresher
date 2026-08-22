namespace AuthenticationService.Exceptions;

public class InvalidRoleException(string role) : Exception($"Role '{role}' is invalid.")
{
    public string Role { get; } = role;
}
