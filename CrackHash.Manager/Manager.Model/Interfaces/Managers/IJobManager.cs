using System.Collections.ObjectModel;
using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Managers;

public interface IJobManager
{
    Task<bool> PatchJob(string jobId, Collection<string> words, int part);
    Task<Job?> GetJobInWork();
    Task<Job?> DequeueJob();
}