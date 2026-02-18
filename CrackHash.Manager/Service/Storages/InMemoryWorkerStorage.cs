using System.Collections.Concurrent;
using Model.Entities;
using Model.Interfaces.Storages;

namespace Service.Storages;

public class InMemoryWorkerStorage : IWorkerStorage
{
    private ConcurrentBag<Worker> _storage = new();
        
    public Task<bool> RegisterWorker(string url)
    {
        if (_storage.Any(w => w.Url == url))
        {
            return Task.FromResult(false);
        }
        _storage.Add(new Worker(url, DateTime.Now.AddMinutes(1)));
        return Task.FromResult(true);
    }

    public Task<List<string>> GetActualWorkers()
    {
        return Task.FromResult(_storage.Select(x => x.Url).ToList());
    }

    public Task<bool> UpdateWorker(string url, DateTime time)
    {
        _storage.Where(w => w.Url == url).ToList().ForEach(w => w.Expired = time);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteWorker(string url)
    {
        return Task.FromResult(_storage.TryTake(out var _));
    }
}