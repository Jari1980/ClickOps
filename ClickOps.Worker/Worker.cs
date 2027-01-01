using ClickOps.Contracts.Compute;
using ClickOps.Worker.Compute;
using ClickOps.Worker.Messaging;

namespace ClickOps.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ComputeEngine _computeEngine;
    private readonly IComputeJobQueue _queue;
    private readonly IComputeJobStatusReporter _statusReporter;
    private readonly MqttConnectionState _connectionState;

    public Worker(
        ILogger<Worker> logger,
        ComputeEngine computeEngine,
        IComputeJobQueue queue,
        IComputeJobStatusReporter statusReporter,
        MqttConnectionState connectionState)
    {
        _logger = logger;
        _computeEngine = computeEngine;
        _queue = queue;
        _statusReporter = statusReporter;
        _connectionState = connectionState;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("ClickOps Worker started.");

        await _connectionState.Connected.Task.WaitAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            ComputeJob? job = null;

            try
            {
                job = await _queue.DequeueAsync(stoppingToken);

                await _statusReporter.ReportStatusAsync(
                    job.Id,
                    ComputeJobStatus.Running,
                    stoppingToken);

                _logger.LogInformation(
                    "Starting job {JobId} with workload {Workload}.",
                    job.Id,
                    job.Workload);

                await _computeEngine.RunAsync(
                    job.Workload,
                    TimeSpan.FromSeconds(10),
                    stoppingToken);

                await _statusReporter.ReportStatusAsync(
                    job.Id,
                    ComputeJobStatus.Completed,
                    stoppingToken);

                _logger.LogInformation(
                    "Job {JobId} completed.",
                    job.Id);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error processing job {JobId}.",
                    job?.Id);

                if (job is not null)
                {
                    try
                    {
                        await _statusReporter.ReportStatusAsync(
                            job.Id,
                            ComputeJobStatus.Failed,
                            stoppingToken);
                    }
                    catch (Exception reportException)
                    {
                        _logger.LogError(
                            reportException,
                            "Could not report failure for job {JobId}.",
                            job.Id);
                    }
                }
            }
        }

        _logger.LogInformation("ClickOps Worker stopped.");
    }
}