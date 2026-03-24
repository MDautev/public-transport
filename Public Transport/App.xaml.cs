using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using PublicTransport.ViewModel;
using System;
using System.Windows;

namespace PublicTransport
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Setup mock data
                Vehicle myVehicle = new Vehicle();
                myVehicle.SetId(1);
                myVehicle.SetRegNumber("CB 1234 AB");

                VehicleViewModel viewModel = new VehicleViewModel(myVehicle);

                MainWindow mainWindow = new MainWindow(viewModel);
                mainWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                // Fallback logging if Extended is not reachable
                Console.WriteLine($"Startup Error: {ex.Message}");
            }
        }
    }
}