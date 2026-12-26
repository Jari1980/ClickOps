using ClickOps.Contracts.Compute;
using ClickOps.Worker.Compute;

namespace ClickOps.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ComputeEngine _computeEngine;
    private readonly IComputeJobQueue _queue;

    public Worker(
        ILogger<Worker> logger,
        ComputeEngine computeEngine,
        IComputeJobQueue queue)
    {
        _logger = logger;
        _computeEngine = computeEngine;
        _queue = queue;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("ClickOps Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var job = await _queue.DequeueAsync(stoppingToken);

                _logger.LogInformation(
                    "Starting job {JobId} with workload {Workload}.",
                    job.Id,
                    job.Workload);

                await _computeEngine.RunAsync(
                    job.Workload,
                    TimeSpan.FromSeconds(10),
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
                _logger.LogError(ex, "Error processing computation job.");
            }
        }

        _logger.LogInformation("ClickOps Worker stopped.");
    }
}