using Api.Background;
using Model.Interfaces.Clients;
using Model.Interfaces.Managers;
using Model.Interfaces.Storages;
using Service.Clients;
using Service.Managers;
using Service.Storages;

namespace Api.DependencyInjection;

public static class DependencyExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddStorages()
            .AddClients()
            .AddManagers()
            .AddBackgroundServices();
    }

    private static IServiceCollection AddManagers(this IServiceCollection services)
    {
        return services
            .AddScoped<IHashManager, HashManager>()
            .AddScoped<IJobManager, JobManager>()
            .AddScoped<IWorkerManager, WorkerManager>()
            .AddScoped<IRequestManager, RequestManager>()
            .AddScoped<IAlphabetManager, AlphabetManager>()
            .AddScoped<ITaskManager, TaskManager>();
    }

    private static IServiceCollection AddStorages(this IServiceCollection services)
    {
        return services
            .AddSingleton<IJobStorage, InMemoryJobStorage>()
            .AddSingleton<IWorkerStorage, InMemoryWorkerStorage>()
            .AddScoped<IAlphabetStorage, AlphabetStorage>();
    }

    private static IServiceCollection AddClients(this IServiceCollection services)
    {
        return services
            .AddScoped<IWorkerClient, RestWorkerClient>();
    }

    private static IServiceCollection AddBackgroundServices(this IServiceCollection services)
    {
        return services
            .AddHostedService<QueueService>();
    }
}