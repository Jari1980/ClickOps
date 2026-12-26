using System;
using System.Collections.Generic;
using System.Text;

namespace ClickOps.Contracts.Compute;

public class ComputeJobUpdate
{
    public Guid Id { get; init; }

    public string Workload { get; init; } = string.Empty;

    public ComputeJobStatus Status { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? StartedAt { get; init; }

    public DateTime? CompletedAt { get; init; }
}
