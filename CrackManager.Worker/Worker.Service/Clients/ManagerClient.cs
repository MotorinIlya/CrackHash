using Microsoft.Extensions.Logging;
using Worker.Model.Interfaces.Clients;

namespace Worker.Service.Clients;

public class ManagerClient(IHttpClientFactory clientFactory, ILogger<ManagerClient> logger) : IManagerClient
{
    public async Task<bool> SendAsync(HttpRequestMessage req)
    {
        logger.LogDebug("Sending request to manager: {Url}", req.RequestUri);
        
        var client = clientFactory.CreateClient();
        
        try
        {
            var response = await client.SendAsync(req);
            var isSuccess = response.IsSuccessStatusCode;
            
            if (isSuccess)
            {
                logger.LogInformation("Request to manager {Url} succeeded with status {StatusCode}", 
                    req.RequestUri, response.StatusCode);
            }
            else
            {
                logger.LogWarning("Request to manager {Url} failed with status {StatusCode}", 
                    req.RequestUri, response.StatusCode);
            }
            
            return isSuccess;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception while sending request to manager {Url}", req.RequestUri);
            return false;
        }
    }
}
