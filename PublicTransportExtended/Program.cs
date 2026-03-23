using Microsoft.Extensions.Logging;
using PublicTransport;
using PublicTransport.Model;
using PublicTransport.Others;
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
                // Тест на HashLogger
                var logger = LoggerHelper.GetLogger("TestLogger");
                logger.LogInformation("Тестово информационно съобщение");
                logger.LogWarning("Тестово предупреждение");
                logger.LogError("Тестова грешка");

                // Тест на User от Welcome проекта
                User user = new User();
                user.SetNames("Тест Потребител");
                user.SetPassword("password");
                user.SetEmail("test@test.com");
                user.SetRole(UserRolesEnum.STUDENT); // вече използва enum

                UserViewModel viewModel = new UserViewModel(user);
                Console.WriteLine($"Създаден потребител: {viewModel.Names}");

                // Тест на DisplayError (ще хвърли грешка)
                MainWindow mainWindow = new MainWindow(viewModel);
                mainWindow.DisplayError(); // Това ще хвърли грешка

            }
            catch(Exception ex)
            {
                // Прихващаме грешката и я логваме
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Прихваната грешка: {ex.Message}");

                // Логваме чрез делегат
                ActionOnError errorLog = Delegates.Log2;
                errorLog($"Грешка в Main: {ex.Message}");

                Console.ResetColor();
            }
            finally
            {
                Console.WriteLine("Executed in any case!");
            }
            
        }
    }
}
