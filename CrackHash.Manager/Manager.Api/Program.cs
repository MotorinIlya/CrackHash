using Manager.Api.Background;
using Manager.Api.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServices(builder.Configuration);
builder.Services.AddControllers().AddXmlSerializerFormatters();

var app = builder.Build();

// Configure logging
app.Logger.LogInformation("CrackHash.Manager application starting...");

app.UseRouting();
app.MapControllers();

app.Logger.LogInformation("CrackHash.Manager application started successfully");

app.Run();
