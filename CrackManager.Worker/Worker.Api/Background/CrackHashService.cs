using Microsoft.Extensions.Logging;
using Worker.Model.Entities;
using Worker.Model.Interfaces.Managers;

namespace Worker.Api.Background;

public class CrackHashService(ICrackHashManager manager, ILogger<CrackHashService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("CrackHashService started");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogDebug("Processing crack hash task...");
                await manager.CrackHash();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in CrackHashService");
            }
            
            await Task.Delay(Const.TimeToWait, stoppingToken);
        }
        
        logger.LogInformation("CrackHashService stopped");
    }
}
