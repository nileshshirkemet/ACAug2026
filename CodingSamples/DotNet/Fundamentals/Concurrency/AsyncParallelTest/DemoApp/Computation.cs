using System.Diagnostics;

namespace DemoApp;

class Computation
{
    private Stopwatch clock = new();

    private static long CalculatedValue(int originalValue)
    {
        Thread.Sleep(100 * originalValue);
        return (long)originalValue * originalValue;
    }    

    public long Compute(int first, int last)
    {
        clock.Start();
        return Enumerable.Range(first, last - first + 1)
            .AsParallel() //splits the incoming sequence into subsequences
            .Select(CalculatedValue) //each using a separate task for processing
            .Sum();
    }

    public Task<long> ComputeAsync(int first, int last)
    {
        return Task<long>.Run(() => Compute(first, last));
    }

    public double Time()
    {
        clock.Stop();
        return clock.Elapsed.TotalSeconds;
    }
}