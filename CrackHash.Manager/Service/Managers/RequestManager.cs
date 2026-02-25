using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using Model.Entities;
using Model.Interfaces.Managers;
using Service.Extensions;
using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Request;

namespace Service.Managers;

public class RequestManager : IRequestManager
{
    public HttpRequestMessage BuildWorkerMessage(Job job, int part, Collection<string> alphabet, string domain)
    {
        var requestSchema = GetSchema(job, part, alphabet);
        
        var message = new HttpRequestMessage(HttpMethod.Post, domain + "/internal/api/worker/hash/crack/task");
        var json = JsonSerializer.Serialize(requestSchema);
        message.Content = new StringContent(json, Encoding.UTF8, "application/json");
        return message;
    }

    private Schema.CrackHashManagerRequest GetSchema(Job job, int part, Collection<string> alphabet)
    {
        var request = new Schema.CrackHashManagerRequest()
        {
            Hash = job.Hash,
            MaxLength = job.MaxLength,
            PartCount = job.Workers.Count,
            PartNumber = part,
            RequestId = job.Id
        };
        request.Alphabet.AddRange(alphabet);
        return request;
    }
}