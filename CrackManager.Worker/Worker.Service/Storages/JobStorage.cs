using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Worker.Model.Entities;
using Worker.Model.Interfaces.Storages;

namespace Worker.Service.Storages;

public class JobStorage : IJobStorage
{
    private readonly Channel<Job> _channel = Channel.CreateUnbounded<Job>();
    private readonly ILogger<JobStorage> _logger;
    
    public JobStorage(ILogger<JobStorage> logger)
    {
        _logger = logger;
    }
    
    public async Task<bool> WriteJob(Job job)
    {
        try
        {
            await _channel.Writer.WriteAsync(job);
            _logger.LogDebug("Job {JobId} written to channel, part {Part}", job.JobId, job.PartNumber);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error writing job {JobId} to channel", job.JobId);
            return false;
        }
    }

    public async Task<Job?> TakeJob()
    {
        if (_channel.Reader.TryRead(out var job))
        {
            _logger.LogDebug("Read job {JobId} from channel, part {Part}", job.JobId, job.PartNumber);
            return job;
        }
        
        _logger.LogTrace("No jobs available in channel");
        return null;
    }
}
