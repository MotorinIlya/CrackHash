using Manager.Model.Entities;
using Manager.Model.Interfaces.Managers;

namespace Manager.Api.Background;

public class HealthcheckService(
    IWorkerManager manager, 
    ILogger<HealthcheckService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Healthcheck service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var workers = await manager.GetAllWorkers();
            foreach (var worker in workers)
            {
                var status = await manager.CheckHealthWorker(worker);
                if (!status)
                {
                    await manager.DeleteWorker(worker);
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(Const.TimeToWaitInSecondsForHealth), stoppingToken);
        }
    }
}