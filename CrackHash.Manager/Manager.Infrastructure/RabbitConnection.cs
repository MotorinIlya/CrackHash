using RabbitMQ.Client;

namespace Manager.Infrastructure;

public class RabbitConnection
{
    public static async Task<IConnection> GetConnection(RabbitMqSettings settings)
    {
        var factory = new ConnectionFactory
        {
            HostName = settings.HostName,
            Port = settings.Port,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost
        };
        return await factory.CreateConnectionAsync();
    }
}