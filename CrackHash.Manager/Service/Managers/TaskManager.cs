using Model.Entities;
using Model.Interfaces.Clients;
using Model.Interfaces.Managers;

namespace Service.Managers;

public class TaskManager(
    IJobManager jobManager,
    IAlphabetManager alphabetManager,
    IRequestManager requestManager,
    IWorkerManager workerManager,
    IWorkerClient workerClient) : ITaskManager
{
    public async Task<bool> TryTakeTaskAsync()
    {
        var job = await jobManager.GetJobInWork();
        if (job is null || job.JobStatus != Status.Done)
        {
            return false;
        }
        var workers = await workerManager.GetAllWorkers();
        var alphabet = await alphabetManager.GetAlphabetAsync(AlphabetType.LatinLowercase);

        for (var part = 0; part < workers.Count; part++)
        {
            var request = requestManager.BuildWorkerMessage(job, part, alphabet, workers[part]);
            var status = await workerClient.SendAsync(request);
            if (!status)
            {
                job.JobStatus = Status.Failed;
                return false;
            }
        }
        job.JobStatus = Status.InProgress;
        return true;
    }

    public async Task DeleteAllFinishedTasks()
    {
        var job = await jobManager.GetJobInWork();
        while (job is not null && job.JobStatus == Status.Done)
        {
            job = await jobManager.DequeueJob();
        }
    }
}