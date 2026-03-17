using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Storages;

public class InMemoryWorkerStorage(ILogger<InMemoryWorkerStorage> logger) : IWorkerStorage
{
    private ConcurrentBag<Worker> _storage = new();
        
    public Task<bool> RegisterWorker(string url)
    {
        if (_storage.Any(w => w.Url == url))
        {
            logger.LogWarning("Worker {Url} already registered", url);
            return Task.FromResult(false);
        }
        
        var worker = new Worker(url, DateTime.Now.AddMinutes(1));
        _storage.Add(worker);
        
        logger.LogInformation("Worker {Url} registered successfully, expires at {Expired}", url, worker.Expired);
        
        return Task.FromResult(true);
    }

    public Task<List<string>> GetActualWorkers()
    {
        var workers = _storage.Select(x => x.Url).ToList();
        logger.LogTrace("Retrieved {Count} workers from storage", workers.Count);
        return Task.FromResult(workers);
    }

    public Task<bool> UpdateWorker(string url, DateTime time)
    {
        _storage.Where(w => w.Url == url).ToList().ForEach(w => w.Expired = time);
        logger.LogDebug("Updated worker {Url} expiration to {Time}", url, time);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteWorker(string url)
    {
        var result = _storage.TryTake(out var worker);
        
        if (result)
        {
            logger.LogInformation("Worker {Url} deleted successfully", url);
        }
        else
        {
            logger.LogWarning("Failed to delete worker {Url}", url);
        }
        
        return Task.FromResult(result);
    }
}
