using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using PublicTransport.Others;
using PublicTransport.Services;
using PublicTransport.ViewModel;
using PublicTransportExtended.Helpers;
using PublicTransportExtended.Loggers;
using PublicTransportExtended.Others;
using System;
using System.Collections.Generic;

namespace PublicTransportExtended
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                // 1. AuthService Setup 
                AuthService authService = new AuthService();

                // ========================================================
                // ИЗВИКВАНЕ НА ФУНКЦИЯТА ЗА ПРИМЕРНИ ДАННИ (Новата задача)
                // ========================================================
                SeedSampleData(authService);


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

                // 2. HashLogger Task 
                var logger = LoggerHelper.GetLogger("SystemLogger");
                EventId loginEventId = new EventId(202, "UserLogin");

                logger.LogInformation(loginEventId, $"User {user?.Username} accessed the system.");

                if (logger is HashLogger hashLogger)
                {
                    Console.WriteLine("--- Current Logs ---");
                    hashLogger.PrintAllLogs(); 

                    // ИЗТРИВАНЕ ПО ID 
                    Console.WriteLine($">>> Deleting log with ID: {loginEventId.Id}");
                    hashLogger.DeleteEvent(loginEventId.Id);

                    Console.WriteLine("--- Logs After Deletion ---");
                    hashLogger.PrintAllLogs();
                }

                // 3. Trigger test error for Delegates
                throw new Exception("Auth test completed. Triggering delegate check.");

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                // Използване на делегат ActionOnError 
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

        // ====================================================================
        // НОВАТА ФУНКЦИЯ: Попълва примерни данни при стартиране на програмата
        // ====================================================================
        static void SeedSampleData(AuthService authService)
        {
            Console.WriteLine(">>> Стартиране на системата: Зареждане на примерни данни...");

            // 1. Създаване на примерни превозни средства
            Vehicle v1 = new Vehicle(); v1.SetId(1); v1.SetRegNumber("CB1234AA"); v1.SetLineId(94); v1.SetStatus("Active");
            Vehicle v2 = new Vehicle(); v2.SetId(2); v2.SetRegNumber("PB5678BB"); v2.SetLineId(280); v2.SetStatus("Active");
            Vehicle v3 = new Vehicle(); v3.SetId(3); v3.SetRegNumber("V9999CC"); v3.SetLineId(111); v3.SetStatus("Inactive");

            // Използваме функцията от Issue #12, за да ги добавим
            Vehicle.InsertMultipleVehiclesWithLINQ(new List<Vehicle> { v1, v2, v3 });

            // 2. Създаване на примерни потребители
            authService.Register("admin_user", "admin123", UserRole.Admin);
            authService.Register("driver_ivan", "buspass", UserRole.Driver);
            authService.Register("controller_anna", "check123", UserRole.Controller);

            Console.WriteLine(">>> Примерните данни (3 превозни средства и 3 потребителя) са успешно заредени!\n");
            Console.WriteLine(new string('-', 30));
        }
    }
}