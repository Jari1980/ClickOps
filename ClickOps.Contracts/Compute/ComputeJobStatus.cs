using System;
using System.Collections.Generic;
using System.Text;

namespace ClickOps.Contracts.Compute;

public enum ComputeJobStatus
{
    Queued,
    Running,
    Completed,
    Failed
}
