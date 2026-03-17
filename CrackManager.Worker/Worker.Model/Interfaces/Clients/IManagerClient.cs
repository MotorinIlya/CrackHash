namespace Worker.Model.Interfaces.Clients;


public interface IManagerClient
{
    Task<bool> SendAsync(HttpRequestMessage message);
}