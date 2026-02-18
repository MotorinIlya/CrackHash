using Model.Entities;

namespace Model.Interfaces.Storages;

public interface IJobStorage
{
    Task<string> CreateJob(List<string> workers, string hash, int maxLength);
    Task<bool> UpdateJob(
        string jobId,
        List<string>? workers = null,
        List<string>? words = null,
        string? status = null);
    Task<bool> DequeueJob(string jobId);
    Task<Job> GetJob(string jobId);
}