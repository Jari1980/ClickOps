namespace ClickOps.Contracts.Compute;

public class ComputeJobStatusMessage
{
    public Guid Id { get; set; }

    public ComputeJobStatus Status { get; set; }
}