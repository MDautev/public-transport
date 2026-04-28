using System.Windows;
using PublicTransport.Views;

namespace PublicTransport
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ТЕСТ 1: Директно показване на AddVehicleWindow
            //var testWindow = new AddVehicleWindow();
            //testWindow.ShowDialog();

            // ТЕСТ 2: Директно показване на VehicleSearchWindow
            //var testWindow = new VehicleSearchWindow();
            //testWindow.ShowDialog();

            // ТЕСТ 3: Директно показване на LogWindow
            // var testWindow = new LogWindow();
            // testWindow.ShowDialog();

            // ТЕСТ 4: Нормално стартиране с MainWindow
            var window = new MainWindow();
            window.Show();
        }
    }
}