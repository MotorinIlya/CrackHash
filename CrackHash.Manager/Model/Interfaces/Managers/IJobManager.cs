using Microsoft.VisualBasic;

namespace Model.Interfaces.Managers;

public interface IJobManager
{
    Task<bool> PatchJob(Collection words);
}