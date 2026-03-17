using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Managers;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Managers;

public class JobManager(IJobStorage storage, ILogger<JobManager> logger) : IJobManager
{
    public async Task<bool> PatchJob(string jobId, Collection<string> words, int part)
    {
        logger.LogDebug("Patching job {JobId}, part {Part}, words count: {WordsCount}", jobId, part, words.Count);
        var status = await storage.UpdateJob(jobId, words: words.ToList(), part);
        if (!status)
        {
            logger.LogWarning("Job {JobId} not updated, FAIL", jobId);
            return false;
        }
        logger.LogInformation("Job {JobId} patched", jobId);
        var job = await storage.GetJob(jobId);
        if (CheckWorkersOnFinish(job.Workers))
        {
            logger.LogInformation("All workers finished");
            job.JobStatus = Status.Done;
        }

        return true;
    }

    public Task<Job?> GetJobInWork()
    {
        logger.LogDebug("Getting next job from queue");
        return storage.PeekJob();
    }

    public Task<Job?> DequeueJob()
    {
        logger.LogDebug("Dequeuing job from queue");
        return storage.DequeueJob();
    }

    private bool CheckWorkersOnFinish(List<(string, bool)> workers)
    {
        foreach (var worker in workers)
        {
            if (worker.Item2 == false)
            {
                return false;
            }
        }
        return true;
    }
}
