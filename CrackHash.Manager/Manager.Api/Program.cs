using Manager.Api.DependencyInjection;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddServices(builder.Configuration);
        builder.Services.AddControllers().AddXmlSerializerFormatters();

        var app = builder.Build();
        
        app.Logger.LogInformation("CrackHash.Manager application starting...");

        app.UseRouting();
        app.MapControllers();

        app.Logger.LogInformation("CrackHash.Manager application started successfully");

        app.Run();
    }
}

