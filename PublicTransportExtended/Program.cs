using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using PublicTransport.Services;
using PublicTransportExtended.Helpers;
using PublicTransportExtended.Loggers;
using PublicTransportExtended.Others;
using System;
using System.Collections.Generic; // Добавено, за да не гърми List<Vehicle>

namespace PublicTransportExtended
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            try
            {
                // Използване на DatabaseLogger вместо конзолния
                var dbLogger = LoggerHelper.GetDatabaseLoggerInstance("MainSystem");

                dbLogger.LogInformation(new EventId(100, "SystemStart"), "Системата стартира успешно!");

                // 1. AuthService Setup 
                AuthService authService = new AuthService();

                // Зареждане на примерни данни
                SeedSampleData(authService, dbLogger);

                // Регистрираме нов потребител
                dbLogger.LogInformation(new EventId(101, "UserRegistration"), "Опит за регистрация на нов потребител...");
                authService.Register("john_doe", "securePass123", UserRole.Passenger);
                dbLogger.LogInformation(new EventId(102, "UserRegistered"), "Потребител john_doe е регистриран успешно!");

                // Опитваме се да влезем в системата
                dbLogger.LogInformation(new EventId(103, "UserLogin"), "Опит за вход на john_doe...");
                User user = authService.Login("john_doe", "securePass123");

                if (user != null)
                {
                    dbLogger.LogInformation(new EventId(104, "LoginSuccess"), $"Успешен вход като: {user.Username}");
                    Console.WriteLine($"Successfully logged in as: {user.Username}");
                }
                else
                {
                    dbLogger.LogWarning(new EventId(105, "LoginFailed"), "Неуспешен опит за вход!");
                }

                Console.WriteLine("\n" + new string('-', 50) + "\n");

                // 2. Добавяне на още тестови логове
                TestLogging(dbLogger);

                // 3. Показване на всички логове от таблицата
                DatabaseLogger.PrintAllLogs();
                DatabaseLogger.PrintLogsSummary();

                // 4. Демонстрация на изтриване на логове
                Console.WriteLine("\n>>> Демонстрация на изтриване на логове:");
                dbLogger.LogInformation(new EventId(200, "Test"), "Това е тестов лог за изтриване");

                DatabaseLogger.PrintAllLogs();

                Console.WriteLine("\n>>> Изтриване на лог с ID 1:");
                DatabaseLogger.DeleteLog(1);

                DatabaseLogger.PrintAllLogs();

                Console.WriteLine("\n>>> Изтриване на всички Warning логове:");
                int deleted = DatabaseLogger.DeleteLogsByCriterion(l => l.GetLevel() == "Warning");
                Console.WriteLine($"Изтрити {deleted} лога.");

                DatabaseLogger.PrintAllLogs();

                // 5. Филтриране на логове
                Console.WriteLine("\n>>> Филтриране - само Information логове:");
                var infoLogs = DatabaseLogger.GetLogsByLevel("Information");
                foreach (var log in infoLogs)
                {
                    Console.WriteLine(log.GetFormattedLog());
                }

                Console.WriteLine("\n>>> Филтриране - логове от категория MainSystem:");
                var systemLogs = DatabaseLogger.GetLogsByCategory("MainSystem");
                foreach (var log in systemLogs)
                {
                    Console.WriteLine(log.GetFormattedLog());
                }

                // ==========================================
                // ДЕМОНСТРАЦИЯ НА ISSUE #8 (HashLogger)
                // ==========================================
                Console.WriteLine("\n>>> Демонстрация на Issue #8 (Търсене в HashLogger):");
                HashLogger testHashLogger = new HashLogger("Issue8_Test");
                testHashLogger.Log<string>(LogLevel.Error, new EventId(999), "КРИТИЧНА ГРЕШКА: Автобусът спука гума!", null, (s, e) => s);

                // Търсим я по ID!
                testHashLogger.PrintMessageByEventId(999);
                // ==========================================

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                var errorLogger = LoggerHelper.GetDatabaseLoggerInstance("ErrorHandler");
                errorLogger.LogError(new EventId(999, "UnhandledException"), ex, "Необработено изключение!");
                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("\nНатиснете Enter за край...");
                Console.ReadLine();
            }
        }

        static void SeedSampleData(AuthService authService, DatabaseLogger logger)
        {
            logger.LogInformation(new EventId(1, "SeedStart"), "Стартиране на зареждане на примерни данни...");

            // 1. Създаване на примерни превозни средства
            Vehicle v1 = new Vehicle(); v1.SetId(1); v1.SetRegNumber("CB1234AA"); v1.SetLineId(94); v1.SetStatus("Active");
            Vehicle v2 = new Vehicle(); v2.SetId(2); v2.SetRegNumber("PB5678BB"); v2.SetLineId(280); v2.SetStatus("Active");
            Vehicle v3 = new Vehicle(); v3.SetId(3); v3.SetRegNumber("V9999CC"); v3.SetLineId(111); v3.SetStatus("Inactive");

            Vehicle.InsertMultipleVehiclesWithLINQ(new List<Vehicle> { v1, v2, v3 });
            logger.LogInformation(new EventId(2, "VehiclesAdded"), "Добавени 3 превозни средства");

            // 2. Създаване на примерни потребители
            authService.Register("admin_user", "admin123", UserRole.Admin);
            authService.Register("driver_ivan", "buspass", UserRole.Driver);
            authService.Register("controller_anna", "check123", UserRole.Controller);
            logger.LogInformation(new EventId(3, "UsersAdded"), "Добавени 3 потребители");

            logger.LogInformation(new EventId(4, "SeedComplete"), "Зареждането на примерни данни завърши успешно!");
        }

        static void TestLogging(DatabaseLogger logger)
        {
            logger.LogDebug(new EventId(10, "Debug"), "Това е debug съобщение");
            logger.LogInformation(new EventId(11, "Info"), "Това е информационно съобщение");
            logger.LogWarning(new EventId(12, "Warning"), "Това е предупреждение");
            logger.LogError(new EventId(13, "Error"), "Това е грешка");
            logger.LogCritical(new EventId(14, "Critical"), "Това е критична грешка");

            // Тестово изключение
            try
            {
                throw new InvalidOperationException("Тестово изключение за логване");
            }
            catch (Exception ex)
            {
                logger.LogError(new EventId(15, "ExceptionTest"), ex, "Възникна изключение при тестване");
            }
        }
    }
}