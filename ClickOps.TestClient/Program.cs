using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5132/hubs/compute")
    .WithAutomaticReconnect()
    .Build();

connection.On<Guid, string>("JobQueued", (jobId, workload) =>
{
    Console.WriteLine($"Job queued: {jobId}");
    Console.WriteLine($"Workload: {workload}");
});

await connection.StartAsync();

Console.WriteLine("Connected to ClickOps.");

//Toggling below to test SignalR communication to worker. 
await connection.InvokeAsync("StartComputation", "Light");
//await connection.InvokeAsync("StartComputation", "Medium");
//await connection.InvokeAsync("StartComputation", "Heavy");

Console.WriteLine("Press Enter to exit.");
Console.ReadLine();

await connection.DisposeAsync();