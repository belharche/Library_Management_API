
namespace Library.WebApi.Middlewares;

using System.ComponentModel.DataAnnotations;
using Library.Application.Exceptions;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            switch (ex)
            {
                case ValidationException validationEx:
                    _logger.LogError(validationEx, "Validation exception");
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync(validationEx.Message);
                    break;

                case BookNotFoundException notFoundEx:
                    _logger.LogError(notFoundEx, "Book not found exception");
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync(notFoundEx.Message);
                    break;

                default:
                    _logger.LogError(ex, "An unhandled exception occurred");
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    await context.Response.WriteAsync("An unexpected error occurred.");
                    break;
            }
        }
    }
}