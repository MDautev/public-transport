using Microsoft.Extensions.Logging;
using PublicTransport.Loggers; // За логъра
using PublicTransport.Model;
using PublicTransport.Others; // За делегатите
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
                Vehicle myVehicle = new Vehicle();
                myVehicle.SetId(1);
                myVehicle.SetRegNumber("СВ 1234 АВ");
                myVehicle.SetDriverName("Петър Петров");
                myVehicle.SetStatus("Active");
                myVehicle.UpdatePosition(42.6977, 23.3219);

                VehicleViewModel viewModel = new VehicleViewModel(myVehicle);

                MainWindow mainWindow = new MainWindow(viewModel);
                mainWindow.DisplayVehicle();

                
                mainWindow.ShowDialog();

                
                mainWindow.DisplayError();
            }
            catch (Exception ex)
            {
                
                var log = new ActionOnError(Delegates.Log);
                log(ex.Message);

                
                
                HashLogger testLogger = new HashLogger("Issue8Test");

                
                testLogger.Log<string>(LogLevel.Error, new EventId(101), ex.Message, null, (s, e) => s);

                
                testLogger.PrintMessageByEventId(101);
            }
        }
    }
}