using System;
using Microsoft.Extensions.Logging;
using PublicTransport.Helpers;

namespace PublicTransport.Others
{
    
    public delegate void ActionOnError(string errorMessage);

    public class Delegates
    {
        public static readonly ILogger logger = LoggerHelper.GetLogger("PublicTransport");

        public static void Log(string error)
        {
            
            logger.LogError(new EventId(101), error);
        }
    }
}