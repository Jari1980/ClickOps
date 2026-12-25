using ClickOps.Worker.Compute;

namespace ClickOps.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ComputeEngine _computeEngine;

    public Worker(
        ILogger<Worker> logger,
        ComputeEngine computeEngine)
    {
        _logger = logger;
        _computeEngine = computeEngine;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("ClickOps Worker started.");

        try
        {
            _logger.LogInformation("Starting Heavy computation.");

            await _computeEngine.RunAsync(
                "heavy",
                TimeSpan.FromSeconds(10),
                stoppingToken);

            _logger.LogInformation("Computation completed.");
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Expected when the application is stopping.
        }
    }
}
