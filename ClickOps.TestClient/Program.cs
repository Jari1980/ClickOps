using ClickOps.Contracts.Compute;
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5132/hubs/compute")
    .WithAutomaticReconnect()
    .Build();

connection.On<ComputeJobUpdate>(
    "JobStatusChanged",
    update =>
    {
        Console.WriteLine(
            $"Job: {update.Id} | " +
            $"Workload: {update.Workload} | " +
            $"Status: {update.Status}");
    });

await connection.StartAsync();

Console.WriteLine("Connected to ClickOps.");

await connection.InvokeAsync(
    "StartComputation",
    "Light");

Console.WriteLine("Job submitted.");

Console.WriteLine("Press Enter to exit.");
Console.ReadLine();

await connection.DisposeAsync();
