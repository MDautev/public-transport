using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using PublicTransport.Others;
using PublicTransport.Services;
using PublicTransport.ViewModel;
using PublicTransportExtended.Helpers;
using PublicTransportExtended.Loggers;
using PublicTransportExtended.Others;
using System;

namespace PublicTransportExtended
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                // 1. AuthService Setup (Заместваме ръчните SetNames)
                AuthService authService = new AuthService();

                // Регистрираме нов студент (това използва BCrypt вътрешно)
                authService.Register("john_doe", "securePass123", UserRole.Passenger);

                // Опитваме се да влезем в системата
                User user = authService.Login("john_doe", "securePass123");

                if (user != null)
                {
                    Console.WriteLine($"Successfully logged in as: {user.Username}");
                    UserViewModel viewModel = new UserViewModel(user);
                    Console.WriteLine($"ViewModel ready for: {viewModel.Names}");
                }

                Console.WriteLine("\n" + new string('-', 30) + "\n");

                [cite_start]// 2. HashLogger Task (Твоята задача - Точка 3) [cite: 21, 25]
                var logger = LoggerHelper.GetLogger("SystemLogger");
                EventId loginEventId = new EventId(202, "UserLogin");

                logger.LogInformation(loginEventId, $"User {user?.Username} accessed the system.");

                if (logger is HashLogger hashLogger)
                {
                    Console.WriteLine("--- Current Logs ---");
                    hashLogger.PrintAllLogs(); // [cite: 23]

                    [cite_start]// ИЗТРИВАНЕ ПО ID (Твоята част от домашното) 
                    Console.WriteLine($">>> Deleting log with ID: {loginEventId.Id}");
                    hashLogger.DeleteEvent(loginEventId.Id);

                    Console.WriteLine("--- Logs After Deletion ---");
                    hashLogger.PrintAllLogs();
                }

                [cite_start]// 3. Trigger test error for Delegates [cite: 16, 17]
                throw new Exception("Auth test completed. Triggering delegate check.");

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                [cite_start]// Използване на делегат ActionOnError [cite: 341, 346]
                ActionOnError errorLog = Delegates.Log2;
                errorLog($"Error: {ex.Message}");
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("\nExecuted in any case!");
                Console.WriteLine("Press Enter to close...");
                Console.ReadLine(); // Спира "белия екран"
            }
        }
    }
}