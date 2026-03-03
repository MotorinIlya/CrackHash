using System.Collections.ObjectModel;
using Model.Entities;

namespace Model.Interfaces.Managers;

public interface IJobManager
{
    Task<bool> PatchJob(string jobId, Collection<string> words, int part);
    Task<Job?> GetJobInWork();
    Task<Job?> DequeueJob();
}