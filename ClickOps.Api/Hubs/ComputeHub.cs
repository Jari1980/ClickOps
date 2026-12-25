using Microsoft.AspNetCore.SignalR;

namespace ClickOps.Api.Hubs;

public class ComputeHub : Hub
{
    public async Task StartComputation(string intensity)
    {
        await Clients.All.SendAsync(
            "ComputationStarted",
            new
            {
                Intensity = intensity,
                StartedAt = DateTime.UtcNow
            });
    }
}
