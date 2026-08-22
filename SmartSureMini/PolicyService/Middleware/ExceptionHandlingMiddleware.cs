using System.Net;
using System.Text.Json;
using PolicyService.Exceptions;

namespace PolicyService.Middleware;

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
            PolicyNotFoundException => ((int)HttpStatusCode.NotFound, "Policy Not Found"),
            UnauthorizedPolicyAccessException => ((int)HttpStatusCode.Forbidden, "Forbidden"),
            DuplicatePolicyNumberException => ((int)HttpStatusCode.Conflict, "Duplicate Policy Number"),
            InvalidPolicyTypeException => ((int)HttpStatusCode.BadRequest, "Invalid Policy Type"),
            InvalidPolicyStatusException => ((int)HttpStatusCode.BadRequest, "Invalid Policy Status"),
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
