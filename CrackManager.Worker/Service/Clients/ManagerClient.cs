using Model.Interfaces.Clients;

namespace Service.Clients;

public class ManagerClient(IHttpClientFactory clientFactory) : IManagerClient
{
    public async Task<bool> SendAsync(HttpRequestMessage req)
    {
        var client =  clientFactory.CreateClient();
        var response = await client.SendAsync(req);
        return await Task.FromResult(response.IsSuccessStatusCode);
    }
}