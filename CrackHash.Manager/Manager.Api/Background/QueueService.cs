using Manager.Model.Entities;
using Microsoft.Extensions.Logging;
using Manager.Model.Interfaces.Managers;

namespace Manager.Api.Background;

public class QueueService(ITaskManager manager, ILogger<QueueService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("QueueService started");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogDebug("Processing queue...");
                await manager.DeleteAllFinishedTasks();
                var taskResult = await manager.TryTakeTaskAsync();
                logger.LogDebug("Task processed, result: {Result}", taskResult);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in QueueService");
            }
            
            await Task.Delay(TimeSpan.FromSeconds(Const.TimeToWaitInSecondsForQueue), stoppingToken);
        }
        
        logger.LogInformation("QueueService stopped");
    }
}
