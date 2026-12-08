using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Tests;

internal sealed class SecurityLogCapture : ILoggerProvider
{
    public ConcurrentQueue<string> Entries { get; } = new();

    public ILogger CreateLogger(string categoryName) => new CaptureLogger(Entries);

    public void Dispose() { }

    private sealed class CaptureLogger(ConcurrentQueue<string> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel == LogLevel.Information;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                var message = formatter(state, exception);
                if (message.StartsWith("Security event ", StringComparison.Ordinal))
                {
                    entries.Enqueue(message);
                }
            }
        }
    }
}
