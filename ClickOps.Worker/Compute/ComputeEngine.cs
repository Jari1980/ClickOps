using System;
using System.Collections.Generic;
using System.Text;

namespace ClickOps.Worker.Compute;

public class ComputeEngine
{
    public async Task RunAsync(
        string intensity,
        TimeSpan duration,
        CancellationToken cancellationToken)
    {
        int workload = intensity.ToLowerInvariant() switch
        {
            "light" => 1,
            "medium" => 2,
            "heavy" => 4,
            _ => throw new ArgumentException("Unknown intensity")
        };

        var tasks = Enumerable.Range(0, workload)
            .Select(_ => Task.Run(
                () => Calculate(duration, cancellationToken),
                cancellationToken));

        await Task.WhenAll(tasks);
    }

    private static void Calculate(
        TimeSpan duration,
        CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        long number = 2;

        while (stopwatch.Elapsed < duration &&
               !cancellationToken.IsCancellationRequested)
        {
            IsPrime(number);
            number++;
        }
    }

    private static bool IsPrime(long number)
    {
        if (number < 2)
            return false;

        for (long i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }
}