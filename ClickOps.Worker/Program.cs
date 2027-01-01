using ClickOps.Contracts.Compute;
using ClickOps.Worker;
using ClickOps.Worker.Compute;
using ClickOps.Worker.Messaging;
using MQTTnet;

var builder = Host.CreateApplicationBuilder(args);

// Shared MQTT client
builder.Services.AddSingleton<IMqttClient>(_ =>
{
    var factory = new MqttClientFactory();
    return factory.CreateMqttClient();
});

// Internal job queue
builder.Services.AddSingleton<
    IComputeJobQueue,
    ComputeJobQueue>();

// MQTT status reporting
builder.Services.AddSingleton<
    IComputeJobStatusReporter,
    MqttJobStatusReporter>();

// Compute engine
builder.Services.AddSingleton<ComputeEngine>();

// Start MQTT consumer before the job worker
builder.Services.AddHostedService<MqttConsumer>();
builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton<MqttConnectionState>();

var host = builder.Build();
host.Run();
