using Worker.Model.Interfaces.Managers;

namespace Worker.Api.Background;

public class RegisterService(IRegisterManager manager,
    IHttpContextAccessor accessor, 
    ILogger<RegisterService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var baseUrl = "http://localhost:5088";
        logger.LogInformation($"service have {baseUrl}");
        await manager.RegisterAsync(baseUrl);
    }
}