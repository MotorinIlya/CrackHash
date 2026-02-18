using Model.Dto;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Service.Managers;

public class WorkerManager(IWorkerStorage storage) : IWorkerManager
{
    public Task<bool> RegisterWorker(WorkerDto worker)
    {
        return storage.RegisterWorker(worker.Url);
    }

    public Task<bool> DeleteWorker(string url)
    {
        return storage.DeleteWorker(url);
    }

    public Task<bool> UpdateExpiredInWorker(string url, DateTime newExpired)
    {
        return storage.UpdateWorker(url, newExpired);
    }
}