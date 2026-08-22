namespace AuthenticationService.Exceptions;

public class DuplicateEmailException(string email) : Exception($"User with email '{email}' already exists.")
{
    public string Email { get; } = email;
}
