using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;

namespace PublicTransportExtended.Loggers
{
    internal class HashLogger : ILogger
    {
        private readonly ConcurrentDictionary<int, string> _logMessages;
        private readonly string _name;

        public HashLogger(string name)
        {
            _name = name;
            _logMessages = new ConcurrentDictionary<int, string>();
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
                                Exception exception, Func<TState, Exception, string> formatter)
        {
            var message = formatter(state, exception);
            switch (logLevel)
            {
                case LogLevel.Critical:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LogLevel.Error:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                case LogLevel.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }

            Console.WriteLine("- LOGGER -");
            var messageToBeLogged = new StringBuilder();
            messageToBeLogged.Append($"[{logLevel}]");
            messageToBeLogged.AppendFormat("[{0}]", _name);
            Console.WriteLine(messageToBeLogged);
            Console.WriteLine($"{message}");
            Console.WriteLine("- LOGGER -");
            Console.ResetColor();

            _logMessages[eventId.Id] = $"[{logLevel}] {_name}: {message}";
        }

        public void PrintAllLogs()
        {
            Console.WriteLine("\n=== ВСИЧКИ ЗАПИСАНИ ЛОГОВЕ ===");
            foreach (var log in _logMessages)
            {
                Console.WriteLine($"ID: {log.Key} | {log.Value}");
            }
            Console.WriteLine("=============================\n");
        }

        public void DeleteEvent(int eventId)
        {
            // TryRemove searches for the key and removes the pair if it exists
            if (_logMessages.TryRemove(eventId, out string removedMessage))
            {
                Console.WriteLine($"[Success] Event {eventId} was deleted: {removedMessage}");
            }
            else
            {
                Console.WriteLine($"[Error] Event {eventId} not found.");
            }
        }
        // ---  ISSUE #8 ---
        public void PrintMessageByEventId(int eventId)
        {
            if (_logMessages.TryGetValue(eventId, out string message))
            {
                Console.WriteLine($"\n[УСПЕХ - ISSUE #8] Намерено съобщение за EventID {eventId}: {message}");
            }
            else
            {
                Console.WriteLine($"\n[ГРЕШКА] Съобщение с EventID {eventId} не е намерено.");
            }
        }
    }
}