using Microsoft.Extensions.Logging;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Clients;
using Manager.Model.Interfaces.Managers;

namespace Manager.Service.Managers;

public class TaskManager(
    IJobManager jobManager,
    IAlphabetManager alphabetManager,
    IRequestManager requestManager,
    IWorkerManager workerManager,
    IWorkerClient workerClient,
    ILogger<TaskManager> logger) : ITaskManager
{
    public async Task<bool> TryTakeTaskAsync()
    {
        var job = await jobManager.GetJobInWork();
        
        if (job is null || job.JobStatus == Status.Done)
        {
            logger.LogDebug("No jobs ready to process. Job: {Job}, Status: {Status}", 
                job?.Id, job?.JobStatus);
            return false;
        }

        if (job.JobStatus == Status.InProgress)
        {
            logger.LogDebug($"Job {job.Id} already in progress");
            return false;
        }
        
        logger.LogInformation("Processing job {JobId}, hash: {Hash}, maxLength: {MaxLength}", 
            job.Id, job.Hash, job.MaxLength);
        
        var workers = await workerManager.GetAllWorkers();
        logger.LogDebug("Found {WorkerCount} workers for job {JobId}", workers.Count, job.Id);
        
        var alphabet = await alphabetManager.GetAlphabetAsync(AlphabetType.LatinLowercaseAndCyphers);
        logger.LogDebug("Retrieved alphabet with {AlphabetCount} characters", alphabet.Count);

        for (var part = 0; part < workers.Count; part++)
        {
            logger.LogDebug("Sending task to worker {WorkerUrl} for part {Part}/{TotalParts}", 
                workers[part], part + 1, workers.Count);
            
            var request = requestManager.BuildWorkerMessage(job, part, alphabet, workers[part]);
            var status = await workerClient.SendAsync(request);
            
            if (!status)
            {
                logger.LogError("Failed to send task to worker {WorkerUrl} for job {JobId}, part {Part}", 
                    workers[part], job.Id, part);
                job.JobStatus = Status.Failed;
                return false;
            }
            
            logger.LogInformation("Successfully sent task to worker {WorkerUrl} for job {JobId}, part {Part}", 
                workers[part], job.Id, part);
        }
        
        job.JobStatus = Status.InProgress;
        logger.LogInformation("Job {JobId} is now in progress, distributed to {WorkerCount} workers", 
            job.Id, workers.Count);
        
        return true;
    }

    public async Task DeleteAllFinishedTasks()
    {
        var job = await jobManager.GetJobInWork();
        var deletedCount = 0;
        
        while (job is not null && (job.JobStatus == Status.Done || job.JobStatus == Status.Failed))
        {
            logger.LogDebug("Deleting finished job {JobId}", job.Id);
            job = await jobManager.DequeueJob();
            deletedCount++;
        }
        
        if (deletedCount > 0)
        {
            logger.LogInformation("Deleted {Count} finished jobs", deletedCount);
        }
    }
}
