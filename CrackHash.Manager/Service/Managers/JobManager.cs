using System.Collections.ObjectModel;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Service.Managers;

public class JobManager(IJobStorage storage) : IJobManager
{
    public Task<bool> PatchJob(string jobId, Collection<string> words)
    {
        return storage.UpdateJob(jobId, words: words.ToList());
    }
}