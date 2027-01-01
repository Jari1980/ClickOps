using ClickOps.Contracts.Compute;
using MQTTnet;
using System.Text;
using System.Text.Json;

namespace ClickOps.Api.Messaging;

public class MqttPublisher : IHostedService
{
    private readonly IMqttClient _client;
    private readonly IConfiguration _configuration;

    public MqttPublisher(IConfiguration configuration)
    {
        _configuration = configuration;

        var factory = new MqttClientFactory();
        _client = factory.CreateMqttClient();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(
                _configuration["Mqtt:Host"] ?? "localhost",
                int.Parse(_configuration["Mqtt:Port"] ?? "1883"))
            .WithCredentials(
                _configuration["Mqtt:Username"],
                _configuration["Mqtt:Password"])
            .WithClientId("clickops-api")
            .Build();

        await _client.ConnectAsync(options, cancellationToken);
    }

    public async Task PublishJobAsync(ComputeJob job)
    {
        if (!_client.IsConnected)
            throw new InvalidOperationException(
                "MQTT client is not connected.");

        var json = JsonSerializer.Serialize(job);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic("clickops/jobs")
            .WithPayload(Encoding.UTF8.GetBytes(json))
            .WithQualityOfServiceLevel(
                MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.PublishAsync(message);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_client.IsConnected)
            await _client.DisconnectAsync();

        _client.Dispose();
    }
}