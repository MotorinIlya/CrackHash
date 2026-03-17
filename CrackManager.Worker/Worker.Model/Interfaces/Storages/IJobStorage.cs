using Worker.Model.Entities;

namespace Worker.Model.Interfaces.Storages;

public interface IJobStorage
{
    Task<bool> WriteJob(Job job);
    Task<Job?> TakeJob();
}   