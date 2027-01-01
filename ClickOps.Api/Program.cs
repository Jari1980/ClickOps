using ClickOps.Api.Compute;
using ClickOps.Api.Hubs;
using ClickOps.Api.Messaging;
using ClickOps.Contracts.Compute;
using MQTTnet;

var builder = WebApplication.CreateBuilder(args);

// MQTT client for status consumer
builder.Services.AddSingleton<IMqttClient>(_ =>
{
    var factory = new MqttClientFactory();
    return factory.CreateMqttClient();
});

// MQTT messaging
builder.Services.AddSingleton<MqttPublisher>();
builder.Services.AddHostedService(sp =>
    sp.GetRequiredService<MqttPublisher>());
builder.Services.AddHostedService<MqttStatusConsumer>();

// API services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();

builder.Services.AddSingleton<ComputeJobStore>();

builder.Services.AddSingleton<
    IComputeJobStatusReporter,
    ComputeJobStatusReporter>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ComputeHub>("/hubs/compute");

app.Run();
