using ClickOps.Worker;
using ClickOps.Worker.Compute;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<ComputeEngine>();

var host = builder.Build();
host.Run();
