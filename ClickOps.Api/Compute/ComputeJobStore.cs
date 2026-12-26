using System.Collections.Concurrent;
using ClickOps.Contracts.Compute;

namespace ClickOps.Api.Compute;

public class ComputeJobStore
{
    private readonly ConcurrentDictionary<Guid, ComputeJob> _jobs = new();

    public void Add(ComputeJob job)
    {
        _jobs.TryAdd(job.Id, job);
    }

    public bool TryGet(Guid id, out ComputeJob? job)
    {
        return _jobs.TryGetValue(id, out job);
    }

    public IReadOnlyCollection<ComputeJob> GetAll()
    {
        return _jobs.Values.ToArray();
    }

    public bool UpdateStatus(
    Guid id,
    ComputeJobStatus status)
    {
        if (!_jobs.TryGetValue(id, out var job))
            return false;

        job.Status = status;

        if (status == ComputeJobStatus.Running)
            job.StartedAt = DateTime.UtcNow;

        if (status == ComputeJobStatus.Completed ||
            status == ComputeJobStatus.Failed)
            job.CompletedAt = DateTime.UtcNow;

        return true;
    }
}
