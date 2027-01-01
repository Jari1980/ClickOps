using System.Text.Json;
using ClickOps.Contracts.Compute;
using Microsoft.Extensions.Hosting;
using MQTTnet;

namespace ClickOps.Api.Messaging;

public class MqttStatusConsumer : BackgroundService
{
    private readonly IMqttClient _client;
    private readonly IConfiguration _configuration;
    private readonly IComputeJobStatusReporter _statusReporter;
    private readonly ILogger<MqttStatusConsumer> _logger;

    public MqttStatusConsumer(
        IMqttClient client,
        IConfiguration configuration,
        IComputeJobStatusReporter statusReporter,
        ILogger<MqttStatusConsumer> logger)
    {
        _client = client;
        _configuration = configuration;
        _statusReporter = statusReporter;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(
                _configuration["Mqtt:Host"] ?? "localhost",
                int.Parse(_configuration["Mqtt:Port"] ?? "1883"))
            .WithCredentials(
                _configuration["Mqtt:Username"],
                _configuration["Mqtt:Password"])
            .WithClientId("clickops-api-status")
            .Build();

        _client.ApplicationMessageReceivedAsync += async args =>
        {
            try
            {
                var payload = args.ApplicationMessage
                    .ConvertPayloadToString();

                var update =
                    JsonSerializer.Deserialize<ComputeJobStatusMessage>(
                        payload);

                if (update is null)
                    return;

                await _statusReporter.ReportStatusAsync(
                    update.Id,
                    update.Status,
                    stoppingToken);
                _logger.LogInformation(
                    "Received status update for job {JobId}: {Status}",
                    update.Id,
                    update.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process MQTT status message.");
            }
        };

        try
        {
            await _client.ConnectAsync(options, stoppingToken);

            var subscription =
                new MqttClientSubscribeOptionsBuilder()
                    .WithTopicFilter("clickops/jobs/status")
                    .Build();

            await _client.SubscribeAsync(
                subscription,
                stoppingToken);

            _logger.LogInformation(
                "Subscribed to clickops/jobs/status.");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
        }
        finally
        {
            if (_client.IsConnected)
                await _client.DisconnectAsync();

            _logger.LogInformation(
                "MQTT status consumer stopped.");
        }
    }
}
