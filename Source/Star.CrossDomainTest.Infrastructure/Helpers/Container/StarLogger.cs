using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;


public sealed class StarLogger : ILogger, IDisposable
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    public LogLevel MinLogLevel { get; set; } = LogLevel.Warning;

    private StarLogger()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && !Console.IsOutputRedirected && !Console.IsErrorRedirected)
        {
            Console.BufferWidth = short.MaxValue - 1;
        }
    }
    public static StarLogger Instance { get; } = new();

    public void Dispose()
    {
    }
    
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception, string> formatter)
    {
        if (IsEnabled(logLevel))
        {
            Console.Out.WriteLine("[testcontainers.org {0:hh\\:mm\\:ss\\.ff}] {1}", _stopwatch.Elapsed, formatter.Invoke(state, exception));
        }
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return this;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel >= MinLogLevel;
    }
}