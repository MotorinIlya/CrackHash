using Model.Interfaces.Clients;
using Model.Interfaces.Managers;

namespace Service.Managers;

public class RegisterManager(IRequestManager manager, IManagerClient client) : IRegisterManager
{
    public async Task RegisterAsync(string url)
    {
        var message = manager.BuildRegisterRequest(url);
        await client.SendAsync(message);
    }
}