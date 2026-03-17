using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Storages;

public class InMemoryJobStorage(ILogger<InMemoryJobStorage> logger) : IJobStorage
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
        
        logger.LogInformation("Created job {JobId} with hash {Hash}, maxLength {MaxLength}, {WorkerCount} workers",
            jobId, hash, maxLength, workers.Count);
        
        return Task.FromResult(jobId);
    }

    public Task<bool> UpdateJob(string jobId, List<string> words, int part)
    {
        if (!_jobs.TryGetValue(jobId, out var job))
        {
            logger.LogWarning("Job {JobId} not found for update", jobId);
            return Task.FromResult(false);
        }
        
        job.Words.AddRange(words);
        
        var valueTuple = job.Workers[part];
        job.Workers[part] = (valueTuple.Item1, true);
        
        logger.LogDebug("Updated job {JobId}, part {Part}, added {WordsCount} words", jobId, part, words.Count);
        
        return Task.FromResult(true);
    }

    public Task<Job?> DequeueJob()
    {
        _jobsQueue.TryDequeue(out var job);
        if (job is null)
        {
            logger.LogDebug("No job to dequeue");
            return Task.FromResult<Job?>(null);
        }
        job.JobStatus = Status.Done;
        
        logger.LogDebug("Dequeued job {JobId}", job.Id);
        
        return Task.FromResult<Job?>(job);
    }

    public Task<Job?> PeekJob()
    {
        var status = _jobsQueue.TryPeek(out var job);
        
        if (status)
        {
            logger.LogTrace("Peeked job {JobId}, status: {Status}", job?.Id, job?.JobStatus);
        }
        
        return status ? Task.FromResult(job) : Task.FromResult<Job?>(null);
    }

    public Task<Job?> GetJob(string jobId)
    {
        if (_jobs.TryGetValue(jobId, out var job))
        {
            logger.LogTrace("Retrieved job {JobId}", jobId);
            return Task.FromResult<Job?>(job);
        }
        
        logger.LogWarning("Job {JobId} not found", jobId);
        return Task.FromResult<Job?>(null);
    }

    public Task<Job?> VerifyJob(string hash, int maxLength)
    {
        foreach (var job in _jobs.Values)
        {
            if (job.Hash == hash &&  job.MaxLength == maxLength)
                return Task.FromResult<Job?>(job);
        }
        return Task.FromResult<Job?>(null);
    }
}
