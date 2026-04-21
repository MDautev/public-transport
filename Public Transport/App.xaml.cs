using Microsoft.Extensions.Logging;
using PublicTransport.Models;
using PublicTransport.ViewModel;
using PublicTransport.Views; 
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

                
                Vehicle myVehicle = new Vehicle();
                myVehicle.SetId(1);
                myVehicle.SetRegNumber("CB 1234 AB");
                myVehicle.SetDriverName("Иван Иванов");
                myVehicle.SetStatus("Active");
                myVehicle.SetLineId(94); 
                myVehicle.UpdatePosition(42.6977, 23.3219); 


                Vehicle.InsertVehicle(myVehicle);

               
                VehicleSearchWindow searchWindow = new VehicleSearchWindow();
                searchWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Startup Error: {ex.Message}");
            }
        }
    }
}