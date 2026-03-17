using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Storages;

public interface IJobStorage
{
    Task<string> CreateJob(List<string> workers, string hash, int maxLength);
    Task<bool> UpdateJob(string jobId, List<string> words, int part);
    Task<Job?> DequeueJob();
    Task<Job?> PeekJob();
    Task<Job?> GetJob(string jobId);
    Task<Job?> VerifyJob(string hash, int maxLength);
}