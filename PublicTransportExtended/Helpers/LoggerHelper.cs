using Microsoft.Extensions.Logging;
using PublicTransportExtended.Loggers;
using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransportExtended.Helpers
{
    public static class LoggerHelper
    {
        public static ILogger GetLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new LoggerProvider());

            return loggerFactory.CreateLogger(categoryName);
        }
        public static ILogger GetFileLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new FileLoggerProvider());
            return loggerFactory.CreateLogger(categoryName);
        }
        // НОВ МЕТОД: Връща DatabaseLogger
        public static ILogger GetDatabaseLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new DatabaseLoggerProvider());
            return loggerFactory.CreateLogger(categoryName);
        }

        // НОВ МЕТОД: Връща DatabaseLogger за работа с Log таблицата
        public static DatabaseLogger GetDatabaseLoggerInstance(string categoryName)
        {
            return new DatabaseLogger(categoryName);
        }
    }
}
