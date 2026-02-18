using System.Collections.Concurrent;
using Model.Entities;
using Model.Interfaces.Storages;

namespace Service.Storages;

public class InMemoryJobStorage : IJobStorage
{
    private readonly ConcurrentDictionary<string, Job> _jobs = new();
    private readonly ConcurrentQueue<Job> _jobsQueue = new();

    public Task<string> CreateJob(List<string> workers, string hash, int maxLength)
    {
        var jobId = Guid.NewGuid().ToString();
        while (_jobs.ContainsKey(jobId))
        {
            jobId = Guid.NewGuid().ToString();
        }

        var job = new Job(jobId, workers, hash, maxLength);
        _ = _jobs.TryAdd(jobId, job);
        _jobsQueue.Enqueue(job);
        
        return Task.FromResult(jobId);
    }

    public Task<bool> UpdateJob(
        string jobId, 
        List<string>? workers = null, 
        List<string>? words = null, 
        string? status = null)
    {
        var job = _jobs[jobId];
        if (workers is not null)
        {
            job.Workers = workers;
        }
        if (words is not null)
        {
            job.Words = words;
        }

        if (status is not null)
        {
            job.JobStatus = status;
        }
        return Task.FromResult(true);
    }

    public Task<bool> DequeueJob(string jobId)
    {
        _jobsQueue.TryDequeue(out _);
        return Task.FromResult(true);
    }

    public Task<Job> GetJob(string jobId)
    {
        return Task.FromResult(_jobs[jobId]);
    }
}