using Microsoft.Extensions.Logging;

namespace PublicTransportExtended.Loggers
{
    public class DatabaseLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
        {
            return new DatabaseLogger(categoryName);
        }

        public void Dispose()
        {
        }
    }
}