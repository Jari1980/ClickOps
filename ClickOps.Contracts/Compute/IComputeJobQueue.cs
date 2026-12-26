namespace ClickOps.Contracts.Compute;

public interface IComputeJobQueue
{
    ValueTask EnqueueAsync(
        ComputeJob job,
        CancellationToken cancellationToken = default);

    ValueTask<ComputeJob> DequeueAsync(
        CancellationToken cancellationToken = default);
}
