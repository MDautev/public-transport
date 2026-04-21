using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PublicTransportExtended.Loggers
{
    public class DatabaseLogger : ILogger
    {
        private readonly string _name;
        private static List<LogEntry> _logDatabase = new List<LogEntry>();
        private static int _nextId = 1;

        public DatabaseLogger(string name)
        {
            _name = name;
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

            var logEntry = new LogEntry();
            logEntry.SetId(_nextId++);
            logEntry.SetTimestamp(DateTime.Now);
            logEntry.SetLevel(logLevel.ToString());
            logEntry.SetCategory(_name);
            logEntry.SetEventId(eventId.Id);
            logEntry.SetEventName(eventId.Name ?? "Unknown");
            logEntry.SetMessage(message);
            logEntry.SetException(exception?.ToString() ?? "");
            logEntry.SetUserInfo(System.Environment.UserName);

            _logDatabase.Add(logEntry);

            // Също така записваме и в конзолата за визуализация
            WriteToConsole(logLevel, logEntry);
        }

        private void WriteToConsole(LogLevel logLevel, LogEntry logEntry)
        {
            var originalColor = Console.ForegroundColor;

            switch (logLevel)
            {
                case LogLevel.Critical:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                case LogLevel.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LogLevel.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case LogLevel.Information:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }

            Console.WriteLine(logEntry.GetFormattedLog());
            Console.ForegroundColor = originalColor;
        }

        // Статични методи за работа с Log таблицата
        public static List<LogEntry> GetAllLogs()
        {
            return _logDatabase.ToList();
        }

        public static List<LogEntry> GetLogsByLevel(string level)
        {
            return _logDatabase.Where(l => l.GetLevel() == level).ToList();
        }

        public static List<LogEntry> GetLogsByCategory(string category)
        {
            return _logDatabase.Where(l => l.GetCategory() == category).ToList();
        }

        public static List<LogEntry> GetLogsByDateRange(DateTime from, DateTime to)
        {
            return _logDatabase.Where(l => l.GetTimestamp() >= from && l.GetTimestamp() <= to).ToList();
        }

        public static List<LogEntry> GetLogsByEventId(int eventId)
        {
            return _logDatabase.Where(l => l.GetEventId() == eventId).ToList();
        }

        public static LogEntry? GetLogById(int id)
        {
            return _logDatabase.FirstOrDefault(l => l.GetId() == id);
        }

        public static bool DeleteLog(int id)
        {
            var log = GetLogById(id);
            if (log != null)
            {
                return _logDatabase.Remove(log);
            }
            return false;
        }

        public static int DeleteLogsByCriterion(Predicate<LogEntry> criterion)
        {
            return _logDatabase.RemoveAll(criterion);
        }

        public static void PrintAllLogs()
        {
            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("=== LOG TABLE ===");
            Console.WriteLine(new string('=', 80));

            foreach (var log in _logDatabase)
            {
                Console.WriteLine(log.GetFormattedLog());
                Console.WriteLine(new string('-', 80));
            }

            Console.WriteLine($"Total logs: {_logDatabase.Count}");
            Console.WriteLine(new string('=', 80) + "\n");
        }

        public static void PrintLogsSummary()
        {
            Console.WriteLine("\n--- LOGS SUMMARY ---");
            var byLevel = _logDatabase.GroupBy(l => l.GetLevel())
                .Select(g => new { Level = g.Key, Count = g.Count() });

            foreach (var item in byLevel)
            {
                Console.WriteLine($"{item.Level}: {item.Count} logs");
            }

            var byCategory = _logDatabase.GroupBy(l => l.GetCategory())
                .Select(g => new { Category = g.Key, Count = g.Count() });

            foreach (var item in byCategory)
            {
                Console.WriteLine($"{item.Category}: {item.Count} logs");
            }
            Console.WriteLine("------------------\n");
        }
    }
}