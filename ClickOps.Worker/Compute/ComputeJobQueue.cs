using System.Threading.Channels;
using ClickOps.Contracts.Compute;

namespace ClickOps.Worker.Compute;

public class ComputeJobQueue
{
    private readonly Channel<ComputeJob> _queue;

    public ComputeJobQueue()
    {
        _queue = Channel.CreateUnbounded<ComputeJob>();
    }

    public async ValueTask EnqueueAsync(
        ComputeJob job,
        CancellationToken cancellationToken = default)
    {
        await _queue.Writer.WriteAsync(job, cancellationToken);
    }

    public async ValueTask<ComputeJob> DequeueAsync(
        CancellationToken cancellationToken = default)
    {
        return await _queue.Reader.ReadAsync(cancellationToken);
    }
}
