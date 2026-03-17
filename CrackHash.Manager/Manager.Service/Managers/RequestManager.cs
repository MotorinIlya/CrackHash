using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Managers;
using Manager.Service.Extensions;
using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Request;

namespace Manager.Service.Managers;

public class RequestManager(ILogger<RequestManager> logger, IOptions<WorkerUrl> options) : IRequestManager
{
    public HttpRequestMessage BuildWorkerMessage(Job job, int part, Collection<string> alphabet, string domain)
    {
        logger.LogDebug("Building worker message for job {JobId}, part {Part}, worker: {Worker}", 
            job.Id, part, domain);
        
        var requestSchema = GetSchema(job, part, alphabet);
        
        var message = new HttpRequestMessage(HttpMethod.Post, domain + Path.JobPath);

        var xml = SerializeToXml(requestSchema);
        
        logger.LogDebug("Request XML: {Xml}", xml);
        
        message.Content = new StringContent(xml, Encoding.UTF8, "application/xml");;
        return message;
    }

    public HttpRequestMessage BuildHealthcheckMessage(string domain)
    {
        logger.LogDebug($"Building worker healthcheck message for {domain}");

        var message = new HttpRequestMessage(HttpMethod.Get, domain + Path.HealthPath);
        return message;
    }


    private Schema.CrackHashManagerRequest GetSchema(Job job, int part, Collection<string> alphabet)
    {
        logger.LogTrace("Creating request schema for job {JobId}, part {Part}, alphabet size: {AlphabetSize}", 
            job.Id, part, alphabet.Count);
        
        var request = new Schema.CrackHashManagerRequest()
        {
            Hash = job.Hash,
            MaxLength = job.MaxLength,
            PartCount = job.Workers.Count,
            PartNumber = part,
            RequestId = job.Id
        };
        request.Alphabet.AddRange(alphabet);
        logger.LogDebug($"alphabet size: {request.Alphabet.Count}");
        return request;
    }
    
    private string SerializeToXml<T>(T obj)
    {
        var serializer = new XmlSerializer(typeof(T));
    
        var settings = new XmlWriterSettings
        {
            Encoding = Encoding.UTF8,
            Indent = true
        };
    
        using (var stream = new MemoryStream())
        using (var writer = XmlWriter.Create(stream, settings))
        {
            serializer.Serialize(writer, obj);
            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }

    private class Path
    {
        public const string JobPath = "/internal/api/worker/hash/crack/task";
        public const string HealthPath = "/internal/api/worker/healthcheck";
    }
}
