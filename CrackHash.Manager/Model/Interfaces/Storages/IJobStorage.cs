using Model.Entities;

namespace Model.Interfaces.Storages;

public interface IJobStorage
{
    Task<string> CreateJob(List<string> workers, string hash, int maxLength);
    Task<bool> UpdateJob(string jobId, List<string> words, int part);
    Task<bool> DequeueJob(string jobId);
    Task<Job?> PeekJob();
    Task<Job> GetJob(string jobId);
}