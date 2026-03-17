using Worker.Model.Entities;
using Worker.Model.Interfaces.Clients;
using Worker.Model.Interfaces.Managers;
using Worker.Model.Interfaces.Storages;
using Worker.Service.Clients;
using Worker.Service.Managers;
using Worker.Service.Storages;

namespace Worker.Api.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddHttpContextAccessor()
            .AddHttpClient()
            .AddIOptions(configuration)
            .AddClients()
            .AddStorages()
            .AddManagers();
    }

    private static IServiceCollection AddManagers(this IServiceCollection services)
    {
        return services
            .AddScoped<IJobManager, JobManager>()
            .AddSingleton<IRegisterManager, RegisterManager>()
            .AddSingleton<IRequestManager, RequestManager>()
            .AddSingleton<ICrackHashManager, CrackHashManager>();
    }

    private static IServiceCollection AddStorages(this IServiceCollection services)
    {
        return services
            .AddSingleton<IJobStorage, JobStorage>();
    }

    private static IServiceCollection AddClients(this IServiceCollection services)
    {
        return services
            .AddSingleton<IManagerClient, ManagerClient>();
    }

    private static IServiceCollection AddIOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ManagerUrl>(configuration.GetSection("ManagerUrl"));
        services.Configure<WorkerUrl>(configuration.GetSection("WorkerUrl"));
        return services;
    }
}