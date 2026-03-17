using Manager.Model.Dto;
using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Managers;

public interface IWorkerManager
{
    Task<bool> RegisterWorker(WorkerDto worker);
    Task<bool> DeleteWorker(string url);
    Task<bool> UpdateExpiredInWorker(string url, DateTime newExpired);
    Task<List<string>> GetAllWorkers();
    Task<bool> CheckHealthWorker(string url);
}