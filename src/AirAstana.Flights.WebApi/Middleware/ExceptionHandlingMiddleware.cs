using System.Net;
using System.Text.Json;
using AirAstana.Flights.Application.Common.Exceptions;
using ValidationException = AirAstana.Flights.Application.Common.Exceptions.ValidationException;

namespace AirAstana.Flights.WebApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (ex is not ValidationException and not AuthenticationException and not NotFoundException)
                _logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

            await WriteProblemAsync(context, ex);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, payload) = ex switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest, (object)new { title = "Validation failed.", errors = ve.Errors }),
            AuthenticationException ae => (HttpStatusCode.Unauthorized, new { title = ae.Message }),
            NotFoundException nfe => (HttpStatusCode.NotFound, new { title = nfe.Message }),
            _ => (HttpStatusCode.InternalServerError, new { title = "An unexpected error occurred." })
        };

        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}
