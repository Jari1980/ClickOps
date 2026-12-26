using ClickOps.Contracts.Compute;
using Microsoft.AspNetCore.SignalR;
using ClickOps.Api.Hubs;

namespace ClickOps.Api.Compute;

public class ComputeJobStatusReporter : IComputeJobStatusReporter
{
    private readonly ComputeJobStore _jobStore;
    private readonly IHubContext<ComputeHub> _hubContext;

    public ComputeJobStatusReporter(
        ComputeJobStore jobStore,
        IHubContext<ComputeHub> hubContext)
    {
        _jobStore = jobStore;
        _hubContext = hubContext;
    }

    public async Task ReportStatusAsync(
        Guid jobId,
        ComputeJobStatus status,
        CancellationToken cancellationToken = default)
    {
        if (!_jobStore.UpdateStatus(jobId, status))
            return;

        if (!_jobStore.TryGet(jobId, out var job) || job is null)
            return;

        var update = new ComputeJobUpdate
        {
            Id = job.Id,
            Workload = job.Workload,
            Status = job.Status,
            CreatedAt = job.CreatedAt,
            StartedAt = job.StartedAt,
            CompletedAt = job.CompletedAt
        };

        await _hubContext.Clients.All.SendAsync(
            "JobStatusChanged",
            update,
            cancellationToken);
    }
}
