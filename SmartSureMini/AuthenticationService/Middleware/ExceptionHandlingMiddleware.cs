using System.Net;
using System.Text.Json;
using AuthenticationService.Exceptions;

namespace AuthenticationService.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception occurred.");
            await WriteErrorAsync(context, ex);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            UserNotFoundException => ((int)HttpStatusCode.NotFound, "User Not Found"),
            InvalidCredentialsException => ((int)HttpStatusCode.Unauthorized, "Invalid Credentials"),
            DuplicateEmailException => ((int)HttpStatusCode.Conflict, "Duplicate Email"),
            InvalidRoleException => ((int)HttpStatusCode.BadRequest, "Invalid Role"),
            _ => ((int)HttpStatusCode.InternalServerError, "Server Error")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var payload = new
        {
            status = statusCode,
            title,
            detail = exception.Message
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
