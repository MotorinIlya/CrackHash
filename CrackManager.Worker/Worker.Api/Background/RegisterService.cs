using Microsoft.Extensions.Options;
using Worker.Model.Entities;
using Worker.Model.Interfaces.Managers;

namespace Worker.Api.Background;

public class RegisterService(IRegisterManager manager,
    IHttpContextAccessor accessor, 
    IOptions<WorkerUrl> workerUrl,
    ILogger<RegisterService> logger) : BackgroundService
{
    private readonly string _workerUrl = workerUrl.Value.Url;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation($"service have {_workerUrl}");
        await manager.RegisterAsync(_workerUrl);
    }
}