using System.Text;
using System.Text.Json;
using ClickOps.Contracts.Compute;
using MQTTnet;

namespace ClickOps.Worker.Messaging;

public class MqttJobStatusReporter : IComputeJobStatusReporter
{
    private readonly IMqttClient _client;

    public MqttJobStatusReporter(IMqttClient client)
    {
        _client = client;
    }

    public async Task ReportStatusAsync(
    Guid jobId,
    ComputeJobStatus status,
    CancellationToken cancellationToken = default)
    {
        if (!_client.IsConnected)
        {
            throw new InvalidOperationException(
                "Cannot report job status: MQTT client is disconnected.");
        }

        var message = new
        {
            Id = jobId,
            Status = status
        };

        var json = JsonSerializer.Serialize(message);

        var mqttMessage = new MqttApplicationMessageBuilder()
            .WithTopic("clickops/jobs/status")
            .WithPayload(Encoding.UTF8.GetBytes(json))
            .WithQualityOfServiceLevel(
                MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.PublishAsync(
            mqttMessage,
            cancellationToken);
    }
}
