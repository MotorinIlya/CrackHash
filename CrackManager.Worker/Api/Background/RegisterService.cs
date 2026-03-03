using Model.Interfaces.Managers;

namespace Api.Background;

public class RegisterService(IRegisterManager manager,
    IHttpContextAccessor accessor, 
    ILogger<RegisterService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // var request = accessor.HttpContext?.Request;
        // if (request == null)
        // {
        //     logger.LogError("HttpContext is null");
        // }
        // var baseUrl = $"{request.Scheme}://{request.Host}";
        var baseUrl = "http://localhost:5088";
        logger.LogInformation($"service have {baseUrl}");
        await manager.RegisterAsync(baseUrl);
    }
}