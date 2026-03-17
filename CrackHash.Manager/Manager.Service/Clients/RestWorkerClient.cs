using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Manager.Model.Entities;
using Manager.Model.Interfaces.Clients;

namespace Manager.Service.Clients;

public class RestWorkerClient(IHttpClientFactory factory, ILogger<RestWorkerClient> logger) : IWorkerClient
{
    public async Task<bool> SendAsync(HttpRequestMessage req)
    {
        logger.LogDebug("Sending request to {Url}", req.RequestUri);
        
        var client = factory.CreateClient();
        
        try
        {
            var response = await client.SendAsync(req);
            var isSuccess = response.IsSuccessStatusCode;
            
            if (isSuccess)
            {
                logger.LogInformation("Request to {Url} succeeded with status {StatusCode}", 
                    req.RequestUri, response.StatusCode);
            }
            else
            {
                logger.LogWarning("Request to {Url} failed with status {StatusCode}", 
                    req.RequestUri, response.StatusCode);
            }
            
            return isSuccess;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception while sending request to {Url}", req.RequestUri);
            return false;
        }
    }
}
