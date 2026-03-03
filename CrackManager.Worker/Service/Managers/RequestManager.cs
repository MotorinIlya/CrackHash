using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model.Entities;
using Model.Interfaces.Managers;
using Ru.Nsu.Ccfit.Schema.Crack.Hash.Response;

namespace Service.Managers;

public class RequestManager(IOptions<ManagerUrl> options, ILogger<RequestManager> logger) : IRequestManager
{
    private readonly ManagerUrl _manager = options.Value;
    private const string PatchCrackRequest = "/api/internal/manager/hash/crack/request";
    private const string RegisterRequest = "/api/internal/manager/register";
    
    public HttpRequestMessage BuildPatchRequest(CrackHashWorkerResponse schema)
    {
        var message = new HttpRequestMessage(HttpMethod.Patch, _manager.Url + PatchCrackRequest);
        var json = JsonSerializer.Serialize(schema);
        message.Content = new StringContent(json, Encoding.UTF8, "application/json");
        return message;
    }

    public HttpRequestMessage BuildRegisterRequest(string url)
    {
        logger.LogInformation($"Sending post request to {_manager.Url + RegisterRequest}");
        var message = new HttpRequestMessage(HttpMethod.Post, _manager.Url + RegisterRequest);
        var json = JsonSerializer.Serialize(new WorkerUrl(url));
        message.Content = new StringContent(json, Encoding.UTF8, "application/json");
        return message;
    }
}