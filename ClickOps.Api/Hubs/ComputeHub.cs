using ClickOps.Api.Compute;
using ClickOps.Api.Messaging;
using ClickOps.Contracts.Compute;
using Microsoft.AspNetCore.SignalR;

namespace ClickOps.Api.Hubs;

public class ComputeHub : Hub
{
    private readonly MqttPublisher _mqttPublisher;
    private readonly ComputeJobStore _jobStore;

    public ComputeHub(
    MqttPublisher mqttPublisher,
    ComputeJobStore jobStore)
    {
        _mqttPublisher = mqttPublisher;
        _jobStore = jobStore;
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

        _jobStore.Add(job);

        await _mqttPublisher.PublishJobAsync(job);

        await Clients.All.SendAsync(
            "JobStatusChanged",
            new ComputeJobUpdate
            {
                Id = job.Id,
                Workload = job.Workload,
                Status = job.Status,
                CreatedAt = job.CreatedAt
            });
    }
}
