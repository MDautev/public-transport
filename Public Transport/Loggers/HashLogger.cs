using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace PublicTransport.Loggers
{
    public class HashLogger : ILogger
    {
        private readonly ConcurrentDictionary<int, string> _logMessages;
        private readonly string _name;

        public HashLogger(string name)
        {
            _name = name;
            _logMessages = new ConcurrentDictionary<int, string>();
        }

        public IDisposable BeginScope<TState>(TState state) => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            var message = formatter(state, exception);
            
            _logMessages[eventId.Id] = message;
        }

        
        public void PrintMessageByEventId(int eventId)
        {
            if (_logMessages.ContainsKey(eventId))
            {
                System.Windows.MessageBox.Show($"Намерено съобщение за EventID {eventId}:\n\n{_logMessages[eventId]}", "Issue #8 Решено!");
            }
        }
    }
}