using System;
using System.Collections.Generic;
using System.Text;

namespace ClickOps.Contracts.Compute;

public class ComputeJob
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Workload { get; init; } = "Light";

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public ComputeJobStatus Status { get; set; } =
        ComputeJobStatus.Queued;
}
