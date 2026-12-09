namespace DispatchLedger.middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    // ASP.NET core configures the logging services when you create the builder 
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation(
            "Incomming Request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path
        );
        await _next(context);
        _logger.LogInformation(
            "Response Code: {StatusCode}",
            context.Response.StatusCode
        );
        // Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
        // await _next(context);
        // Console.WriteLine($"Response: {context.Response.StatusCode}");
    }
}