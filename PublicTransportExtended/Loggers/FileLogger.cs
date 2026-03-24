using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransportExtended.Loggers
{
    public class FileLogger : ILogger
    {
        private readonly string _name;
        private readonly string _filePath;

        public FileLogger(string name)
        {
            _name = name;
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            return null!;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
                                Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var message = formatter(state, exception);
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{logLevel}] {message}";

            try
            {
                File.AppendAllText(_filePath, logEntry + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}

