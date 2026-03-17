using Worker.Api.Background;
using Worker.Api.DependencyInjection;
using Worker.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServices(builder.Configuration);
builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddHostedService<RegisterService>();
builder.Services.AddHostedService<CrackHashService>();

var app = builder.Build();

// Configure logging
app.Logger.LogInformation("CrackHash.Worker application starting...");

app.UseMiddleware<LoggingMiddleware>();
app.UseRouting();
app.MapControllers();

app.Logger.LogInformation("CrackHash.Worker application started successfully");

app.Run();
