using Manager.Api.Background;
using Manager.Infrastructure;
using Manager.Model.Interfaces.Clients;
using Manager.Model.Interfaces.Managers;
using Manager.Model.Interfaces.Storages;
using Manager.Service.Clients;
using Manager.Service.Managers;
using Manager.Service.Storages;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Manager.Api.DependencyInjection;

public static class DependencyExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddIOptions(configuration)
            .AddHttpClient()
            .AddStorages()
            .AddClients()
            .AddManagers()
            .AddBackgroundServices();
    }

    private static IServiceCollection AddManagers(this IServiceCollection services)
    {
        return services
            .AddScoped<IHashManager, HashManager>()
            .AddSingleton<IJobManager, JobManager>()
            .AddSingleton<IWorkerManager, WorkerManager>()
            .AddSingleton<IRequestManager, RequestManager>()
            .AddSingleton<IAlphabetManager, AlphabetManager>()
            .AddSingleton<ITaskManager, TaskManager>();
    }

    private static IServiceCollection AddStorages(this IServiceCollection services)
    {
        return services
            .AddSingleton<IJobStorage, InMemoryJobStorage>()
            .AddSingleton<IWorkerStorage, InMemoryWorkerStorage>()
            .AddSingleton<IAlphabetStorage, AlphabetStorage>();
    }

    private static IServiceCollection AddClients(this IServiceCollection services)
    {
        return services
            .AddSingleton<IWorkerClient, RestWorkerClient>();
    }

    private static IServiceCollection AddBackgroundServices(this IServiceCollection services)
    {
        return services
            .AddHostedService<QueueService>()
            .AddHostedService<HealthcheckService>();
    }

    private static IServiceCollection AddIOptions(this IServiceCollection services, IConfiguration configuration)
    {
        return services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMQ"));
    }

    // private static IServiceCollection AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
    // {
    //     var settings = services.BuildServiceProvider().GetRequiredService<IOptions<RabbitMqSettings>>().Value;
    // }
}