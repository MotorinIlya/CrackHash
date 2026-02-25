using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Api.Background;

public class QueueService(ITaskManager manager) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var status = await manager.TakeTaskAsync();
        }
    }
}