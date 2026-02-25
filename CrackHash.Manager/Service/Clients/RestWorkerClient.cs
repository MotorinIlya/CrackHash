using Model.Interfaces.Clients;

namespace Service.Clients;

public class RestWorkerClient(IHttpClientFactory factory) : IWorkerClient
{
    public async Task<bool> SendAsync(HttpRequestMessage req)
    {
        var client =  factory.CreateClient();
        var response = await client.SendAsync(req);
        return await Task.FromResult(response.IsSuccessStatusCode);
    }
}