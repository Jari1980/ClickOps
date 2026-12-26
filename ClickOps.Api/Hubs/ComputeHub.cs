using ClickOps.Api.Compute;
using ClickOps.Contracts.Compute;
using Microsoft.AspNetCore.SignalR;

namespace ClickOps.Api.Hubs;

public class ComputeHub : Hub
{
    private readonly IComputeJobQueue _queue;

    public ComputeHub(IComputeJobQueue queue)
    {
        _queue = queue;
    }

    public async Task StartComputation(string workload)
    {
        if (workload != "Light" &&
            workload != "Medium" &&
            workload != "Heavy")
        {
            throw new HubException("Invalid workload.");
        }

        var job = new ComputeJob
        {
            Workload = workload
        };

        await _queue.EnqueueAsync(job);

        await Clients.Caller.SendAsync(
            "JobQueued",
            job.Id,
            job.Workload
        );
    }
}
