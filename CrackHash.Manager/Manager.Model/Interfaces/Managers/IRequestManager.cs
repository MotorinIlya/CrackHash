using System.Collections.ObjectModel;
using Manager.Model.Entities;

namespace Manager.Model.Interfaces.Managers;

public interface IRequestManager
{
    HttpRequestMessage BuildWorkerMessage(Job job, int part, Collection<string> alphabet, string domain);
    HttpRequestMessage BuildHealthcheckMessage(string domain);
}