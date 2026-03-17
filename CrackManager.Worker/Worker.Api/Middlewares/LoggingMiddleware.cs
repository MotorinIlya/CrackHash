namespace Worker.Api.Middlewares;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();
        
        var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
        _logger.LogInformation("Received XML: {Xml}", body);
        
        context.Request.Body.Position = 0;
        
        await _next(context);
    }
}