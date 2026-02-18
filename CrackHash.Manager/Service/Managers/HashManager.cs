using Model.Dto;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;

namespace Service.Managers;

public class HashManager(IJobStorage jobStorage, IWorkerStorage workerStorage) : IHashManager
{
    public async Task<JobIdDto> CreateAndStartTaskAsync(HashDto dto)
    {
        var actualWorkers = await workerStorage.GetActualWorkers();
        var jobId = await jobStorage.CreateJob(actualWorkers, dto.Hash, dto.MaxLength);
        return new JobIdDto(jobId);
    }

    public async Task<StatusDto> GetStatus(string jobId)
    {
        var job = await jobStorage.GetJob(jobId);
        return new StatusDto(job.JobStatus, job.Words.ToArray());
    }
}
