using Model.Interfaces.Managers;

namespace Api.Background;

public class CrackHashService(ICrackHashManager manager) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            manager.CrackHash();
            Task.Delay(1000, stoppingToken).Wait(stoppingToken);
        }
        return Task.CompletedTask;
    }
}