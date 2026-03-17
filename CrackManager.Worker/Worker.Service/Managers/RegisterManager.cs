using Microsoft.Extensions.Logging;
using Worker.Model.Interfaces.Clients;
using Worker.Model.Interfaces.Managers;

namespace Worker.Service.Managers;

public class RegisterManager(IRequestManager manager, IManagerClient client, ILogger<RegisterManager> logger) : IRegisterManager
{
    public async Task RegisterAsync(string url)
    {
        logger.LogInformation("Registering worker at manager URL: {Url}", url);
        
        var message = manager.BuildRegisterRequest(url);
        var result = await client.SendAsync(message);
        
        if (result)
        {
            logger.LogInformation("Successfully registered worker at {Url}", url);
        }
        else
        {
            logger.LogWarning("Failed to register worker at {Url}", url);
        }
    }
}
