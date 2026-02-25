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

        var job = new Job(jobId, workers.Select(w => (w, false)).ToList(), hash, maxLength);
        _ = _jobs.TryAdd(jobId, job);
        _jobsQueue.Enqueue(job);
        
        return Task.FromResult(jobId);
    }

    public Task<bool> UpdateJob(string jobId, List<string> words, int part)
    {
        var job = _jobs[jobId];
        job.Words.AddRange(words);
        
        var valueTuple = job.Workers[part];
        job.Workers[part] = (valueTuple.Item1, true);
        
        return Task.FromResult(true);
    }

    public Task<bool> DequeueJob(string jobId)
    {
        _jobsQueue.TryDequeue(out var job);
        if (job is null)
        {
            return Task.FromResult(false);
        }
        job.JobStatus = Status.Done;
        return Task.FromResult(true);
    }

    public Task<Job?> PeekJob()
    {
        var status = _jobsQueue.TryPeek(out var job);
        return status ? Task.FromResult(job) : Task.FromResult<Job?>(null);
    }

    public Task<Job> GetJob(string jobId)
    {
        return Task.FromResult(_jobs[jobId]);
    }
}