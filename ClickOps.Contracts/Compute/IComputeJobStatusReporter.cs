using System;
using System.Collections.Generic;
using System.Text;

namespace ClickOps.Contracts.Compute;

public interface IComputeJobStatusReporter
{
    Task ReportStatusAsync(
        Guid jobId,
        ComputeJobStatus status,
        CancellationToken cancellationToken = default);
}
