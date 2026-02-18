using System.Collections.ObjectModel;

namespace Model.Interfaces.Managers;

public interface IJobManager
{
    Task<bool> PatchJob(string jobId, Collection<string> words);
}