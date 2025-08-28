using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;


public sealed class StarLogger : ILogger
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

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception, string> formatter)
    {
        if (IsEnabled(logLevel))
        {
            if (exception is not null)
            {
                Console.Out.WriteLine("[testcontainers.org {0:hh\\:mm\\:ss\\.ff}] {1}", _stopwatch.Elapsed, formatter.Invoke(state, exception));
            }
            else
            {
                Console.Out.WriteLine("[testcontainers.org {0:hh\\:mm\\:ss\\.ff}]", _stopwatch.Elapsed);
            }
        }
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel >= MinLogLevel;
    }
}