using Novara.Agent.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<FleetService>();
builder.Services.AddSingleton<IFleetService>(sp => sp.GetRequiredService<FleetService>());

var app = builder.Build();

app.MapControllers();

app.Run();
