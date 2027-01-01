using ClickOps.Api.Compute;
using ClickOps.Api.Hubs;
using ClickOps.Contracts.Compute;
using ClickOps.Worker;
using ClickOps.Worker.Compute;
using ClickOps.Api.Messaging;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddSingleton<MqttPublisher>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddSingleton<
    IComputeJobQueue,
    ClickOps.Api.Compute.ComputeJobQueue>();
builder.Services.AddSingleton<ComputeEngine>();
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<ComputeJobStore>();
builder.Services.AddSingleton<
    IComputeJobStatusReporter,
    ComputeJobStatusReporter>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHub<ComputeHub>("/hubs/compute");

app.Run();
