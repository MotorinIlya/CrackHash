using System.Threading.Channels;
using Model.Entities;
using Model.Interfaces.Storages;

namespace Service.Storages;

public class JobStorage : IJobStorage
{
    private Channel<Job> _channel = Channel.CreateUnbounded<Job>();
    public async Task<bool> WriteJob(Job job)
    {
        try
        {
            await _channel.Writer.WriteAsync(job);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
        return true;
    }

    public async Task<Job?> TakeJob()
    {
        return await _channel.Reader.ReadAsync();
    }
}