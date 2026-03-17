using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Worker.Model.Entities;
using Worker.Model.Interfaces.Managers;
using Ru.Nsu.Ccfit.Schema.Crack.Hash.Response;

namespace Worker.Service.Managers;

public class RequestManager(IOptions<ManagerUrl> options, ILogger<RequestManager> logger) : IRequestManager
{
    private readonly ManagerUrl _manager = options.Value;
    private const string PatchCrackRequest = "/api/internal/manager/hash/crack/request";
    private const string RegisterRequest = "/api/internal/manager/register";
    
    public HttpRequestMessage BuildPatchRequest(CrackHashWorkerResponse schema)
    {
        logger.LogTrace("Building patch request for job {JobId}, part {Part}, answers: {AnswersCount}",
            schema.RequestId, schema.PartNumber, schema.Answers.Count);
        
        var message = new HttpRequestMessage(HttpMethod.Patch, _manager.Url + PatchCrackRequest);
        var xml = SerializeToXml(schema);
        message.Content = new StringContent(xml, Encoding.UTF8, "application/xml");
        return message;
    }

    public HttpRequestMessage BuildRegisterRequest(string url)
    {
        logger.LogDebug("Building register request for worker URL: {WorkerUrl}", url);
        
        var message = new HttpRequestMessage(HttpMethod.Post, _manager.Url + RegisterRequest);
        var json = JsonSerializer.Serialize(new WorkerUrl {Url = url});
        message.Content = new StringContent(json, Encoding.UTF8, "application/json");
        
        logger.LogTrace("Register request JSON: {Json}", json);
        
        return message;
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
}
