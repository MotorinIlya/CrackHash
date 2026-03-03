using Model.Entities;

namespace Model.Interfaces.Storages;

public interface IJobStorage
{
    Task<bool> WriteJob(Job job);
    Task<Job?> TakeJob();
}   