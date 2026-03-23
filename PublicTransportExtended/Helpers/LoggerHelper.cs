using Microsoft.Extensions.Logging;
using PublicTransportExtended.Loggers;
using System;
using System.Collections.Generic;
using System.Text;

namespace PublicTransportExtended.Helpers
{
    static class LoggerHelper
    {
        public static ILogger GetLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new LoggerProvider());

            return loggerFactory.CreateLogger(categoryName);
        }
    }
}
