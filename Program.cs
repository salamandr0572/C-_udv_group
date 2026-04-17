using Orleans;
using Orleans.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Orleans
builder.Host.UseOrleans(siloBuilder =>
{
    siloBuilder
        .UseLocalhostClustering()
        .AddMemoryGrainStorage("taskStore");
});

builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "Task Service Running");
app.MapGet("/health", () => "Healthy");

app.Run();
