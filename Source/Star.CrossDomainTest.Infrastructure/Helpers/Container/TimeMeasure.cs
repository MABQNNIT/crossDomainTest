using System.Diagnostics;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class Timer : IDisposable
{
    private readonly Stopwatch _stopwatch;
    private readonly string _name;

    private Timer(string name)
    {
        _stopwatch = Stopwatch.StartNew();
        _name = name;
    }

    public static Timer Start(string name)
    {
        return new Timer(name);
    }

    public void Dispose()
    {
        Console.WriteLine($"{_name} ellapsed in {_stopwatch.Elapsed}");
    }
}