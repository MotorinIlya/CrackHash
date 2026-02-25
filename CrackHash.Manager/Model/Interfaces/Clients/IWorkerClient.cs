namespace Model.Interfaces.Clients;

public interface IWorkerClient
{
    Task<bool> SendAsync(HttpRequestMessage req);
}