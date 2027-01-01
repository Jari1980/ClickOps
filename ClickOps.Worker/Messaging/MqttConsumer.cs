using System.Text.Json;
using ClickOps.Contracts.Compute;
using MQTTnet;

namespace ClickOps.Worker.Messaging;

public class MqttConsumer : BackgroundService
{
    private readonly IMqttClient _client;
    private readonly IComputeJobQueue _queue;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MqttConsumer> _logger;
    private readonly MqttConnectionState _connectionState;

    public MqttConsumer(
        IMqttClient client,
        IComputeJobQueue queue,
        IConfiguration configuration,
        ILogger<MqttConsumer> logger,
        MqttConnectionState connectionState)
    {
        _client = client;
        _queue = queue;
        _configuration = configuration;
        _logger = logger;
        _connectionState = connectionState;

        _client.ApplicationMessageReceivedAsync += async args =>
        {
            try
            {
                var payload = args.ApplicationMessage
                    .ConvertPayloadToString();

                var job = JsonSerializer.Deserialize<ComputeJob>(
                    payload);

                if (job is null)
                {
                    _logger.LogWarning(
                        "Received an empty MQTT job message.");
                    return;
                }

                await _queue.EnqueueAsync(job);

                _logger.LogInformation(
                    "Received job {JobId} with workload {Workload}.",
                    job.Id,
                    job.Workload);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process incoming MQTT message.");
            }
        };
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var host = _configuration["Mqtt:Host"] ?? "localhost";
        var port = int.Parse(
            _configuration["Mqtt:Port"] ?? "1883");

        var username = _configuration["Mqtt:Username"];
        var password = _configuration["Mqtt:Password"];

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithCredentials(username, password)
            .WithClientId("clickops-worker")
            .WithCleanSession()
            .Build();

        try
        {
            _logger.LogInformation(
                "Connecting to MQTT broker at {Host}:{Port}.",
                host,
                port);

            await _client.ConnectAsync(options, stoppingToken);

            var subscribeOptions =
                new MqttClientSubscribeOptionsBuilder()
                    .WithTopicFilter("clickops/jobs")
                    .Build();

            await _client.SubscribeAsync(
                subscribeOptions,
                stoppingToken);

            _logger.LogInformation(
                "Subscribed to clickops/jobs.");

            _connectionState.Connected.TrySetResult();

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown.
        }
        finally
        {
            if (_client.IsConnected)
            {
                await _client.DisconnectAsync();
            }

            _logger.LogInformation(
                "MQTT consumer stopped.");
        }
    }
}