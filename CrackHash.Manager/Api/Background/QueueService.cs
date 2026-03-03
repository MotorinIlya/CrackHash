using Model.Interfaces.Managers;

namespace Api.Background;

public class QueueService(ITaskManager manager) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await manager.DeleteAllFinishedTasks();
            await manager.TryTakeTaskAsync();
            await Task.Delay(new TimeSpan(10000), stoppingToken);
        }
    }
}