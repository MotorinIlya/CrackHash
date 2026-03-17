namespace Manager.Model.Interfaces.Storages;

public interface IWorkerStorage
{
    Task<bool> RegisterWorker(string url);
    Task<List<string>> GetActualWorkers();
    Task<bool> UpdateWorker(string url, DateTime time);
    Task<bool> DeleteWorker(string url);
}