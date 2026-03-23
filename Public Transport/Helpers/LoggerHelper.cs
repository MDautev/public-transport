using Microsoft.Extensions.Logging;
using PublicTransport.Loggers;

namespace PublicTransport.Helpers
{
    public static class LoggerHelper
    {
        public static ILogger GetLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new LoggerProvider());
            return loggerFactory.CreateLogger(categoryName);
        }
    }
}