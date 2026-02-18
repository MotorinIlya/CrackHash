using Model.Dto;

namespace Model.Interfaces.Managers;

public interface IWorkerManager
{
    Task<bool> RegisterWorker(WorkerDto worker);
    Task<bool> DeleteWorker(string url);
    Task<bool> UpdateExpiredInWorker(string url, DateTime newExpired);
}