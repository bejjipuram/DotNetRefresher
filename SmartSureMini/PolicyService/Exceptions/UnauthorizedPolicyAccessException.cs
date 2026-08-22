namespace PolicyService.Exceptions;

public class UnauthorizedPolicyAccessException() : Exception("You are not authorized to access this policy.")
{
}
