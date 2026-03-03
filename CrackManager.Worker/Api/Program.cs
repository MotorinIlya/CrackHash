using Api.Background;
using Api.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServices(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddHostedService<RegisterService>();
builder.Services.AddHostedService<CrackHashService>();

var app = builder.Build();
app.UseRouting();
app.MapControllers();

app.Run();