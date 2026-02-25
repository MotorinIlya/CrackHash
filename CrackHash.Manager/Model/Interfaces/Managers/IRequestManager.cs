using System.Collections.ObjectModel;
using Model.Entities;

namespace Model.Interfaces.Managers;

public interface IRequestManager
{
    HttpRequestMessage BuildWorkerMessage(Job job, int part, Collection<string> alphabet, string domain);
}