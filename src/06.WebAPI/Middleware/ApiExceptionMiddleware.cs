using MyApp.WebAPI.Exceptions;

namespace MyApp.WebAPI.Middleware
{
    public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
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
        catch (BaseApiException ex)
        {
            _logger.LogWarning(ex, "Handled API exception");
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";
            var payload = new { error = ex.ErrorCode, message = ex.Message, details = ex.Details };
            await context.Response.WriteAsJsonAsync(payload);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "INTERNAL_ERROR", message = "An unexpected error occurred" });
        }
    }
}
}