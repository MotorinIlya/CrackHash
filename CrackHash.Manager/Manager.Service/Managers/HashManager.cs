using Microsoft.Extensions.Logging;
using Manager.Model.Dto;
using Manager.Model.Interfaces.Managers;
using Manager.Model.Interfaces.Storages;

namespace Manager.Service.Managers;

public class HashManager(
    IJobStorage jobStorage, 
    IWorkerStorage workerStorage, 
    ILogger<HashManager> logger) : IHashManager
{
    public async Task<JobIdDto> CreateAndStartTaskAsync(HashDto dto)
    {
        logger.LogDebug("Creating task for hash: {Hash}, max length: {MaxLength}", dto.Hash, dto.MaxLength);
        
        var actualWorkers = await workerStorage.GetActualWorkers();
        logger.LogDebug("Found {WorkerCount} active workers", actualWorkers.Count);
        
        var jobId = await jobStorage.CreateJob(actualWorkers, dto.Hash, dto.MaxLength);
        logger.LogInformation("Created job {JobId} with {WorkerCount} workers", jobId, actualWorkers.Count);
        
        return new JobIdDto(jobId);
    }

    public async Task<StatusDto?> GetStatus(string jobId)
    {
        logger.LogDebug("Getting status for job: {JobId}", jobId);
        var job = await jobStorage.GetJob(jobId);
        if (job is null)
        {
            logger.LogWarning("Job {JobId} not found", jobId);
            return null;
        }
        logger.LogDebug("Job {JobId} status: {Status}, words count: {WordsCount}", 
            jobId, job.JobStatus, job.Words.Count);
        
        return new StatusDto(job.JobStatus, job.Words.ToArray());
    }
}
