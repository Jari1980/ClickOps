using MQTTnet;
using System.Text;

namespace ClickOps.Api.Messaging;

public class MqttPublisher
{
    private readonly IMqttClient _client;
    private readonly IConfiguration _configuration;

    public MqttPublisher(IConfiguration configuration)
    {
        _configuration = configuration;

        var factory = new MqttClientFactory();
        _client = factory.CreateMqttClient();
    }

    public async Task ConnectAsync()
    {
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(
                _configuration["Mqtt:Host"],
                int.Parse(_configuration["Mqtt:Port"]!))
            .WithCredentials(
                _configuration["Mqtt:Username"],
                _configuration["Mqtt:Password"])
            .WithClientId("clickops-api")
            .Build();

        await _client.ConnectAsync(options);
    }

    public async Task PublishTestMessageAsync()
    {
        var message = new MqttApplicationMessageBuilder()
            .WithTopic("clickops/test")
            .WithPayload(
                Encoding.UTF8.GetBytes(
                    """{"application":"ClickOps","message":"Hello from ClickOps!"}"""))
            .WithQualityOfServiceLevel(
                MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.PublishAsync(message);
    }

    public async Task DisconnectAsync()
    {
        if (_client.IsConnected)
            await _client.DisconnectAsync();
    }
}