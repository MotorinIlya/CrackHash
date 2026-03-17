using Microsoft.Extensions.Logging;
using Manager.Model.Dto;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Clients;
using Manager.Model.Interfaces.Managers;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Managers;

public class WorkerManager(
    IWorkerStorage storage, 
    IWorkerClient client, 
    IRequestManager requestManager,
    ILogger<WorkerManager> logger) : IWorkerManager
{
    public Task<bool> RegisterWorker(WorkerDto worker)
    {
        logger.LogDebug("Registering worker: {Url}", worker.Url);
        return storage.RegisterWorker(worker.Url);
    }

    public Task<bool> DeleteWorker(string url)
    {
        logger.LogDebug("Deleting worker: {Url}", url);
        return storage.DeleteWorker(url);
    }

    public Task<bool> UpdateExpiredInWorker(string url, DateTime newExpired)
    {
        logger.LogDebug("Updating expiration for worker {Url} to {NewExpired}", url, newExpired);
        return storage.UpdateWorker(url, newExpired);
    }

    public async Task<List<string>> GetAllWorkers()
    {
        var workers = await storage.GetActualWorkers();
        logger.LogDebug("Retrieved {Count} active workers", workers.Count);
        return workers;
    }

    public async Task<bool> CheckHealthWorker(string url)
    {
        var message = requestManager.BuildHealthcheckMessage(url);
        return await client.SendAsync(message);
    }
}
