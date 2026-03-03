using System.Collections.ObjectModel;
using Model.Entities;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Service.Managers;

public class JobManager(IJobStorage storage) : IJobManager
{
    public Task<bool> PatchJob(string jobId, Collection<string> words, int part)
    {
        return storage.UpdateJob(jobId, words: words.ToList(), part);
    }

    public Task<Job?> GetJobInWork()
    {
        return storage.PeekJob();
    }

    public Task<Job?> DequeueJob()
    {
        return storage.DequeueJob();
    }
}