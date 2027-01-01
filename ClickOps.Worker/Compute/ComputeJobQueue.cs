using System.Threading.Channels;
using ClickOps.Contracts.Compute;

namespace ClickOps.Worker.Compute;

public class ComputeJobQueue : IComputeJobQueue
{
    private readonly Channel<ComputeJob> _queue =
        Channel.CreateUnbounded<ComputeJob>();

    public ValueTask EnqueueAsync(
        ComputeJob job,
        CancellationToken cancellationToken = default)
    {
        return _queue.Writer.WriteAsync(job, cancellationToken);
    }

    public ValueTask<ComputeJob> DequeueAsync(
        CancellationToken cancellationToken = default)
    {
        return _queue.Reader.ReadAsync(cancellationToken);
    }
}
