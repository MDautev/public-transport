using Microsoft.Extensions.Logging;
using PublicTransportExtended.Helpers;
using System;
using System.Collections.Generic;
using System.Text;


namespace PublicTransportExtended.Others
{
    internal class Delegates
    {
        private static readonly ILogger logger = LoggerHelper.GetLogger("Delegates");
        public static void Log(string error)
        {
            logger.LogError(error);
        }
        public static void Log2(string error)
        {
            Console.WriteLine("- DELEGATES -");
            Console.WriteLine($"{error}");
            Console.WriteLine("- DELEGATES -");
        }
    }
}
