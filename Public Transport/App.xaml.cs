using PublicTransport.Model;
using PublicTransport.ViewModel;
using System.Windows;
using static System.Net.Mime.MediaTypeNames;

namespace PublicTransport
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            
            Vehicle myVehicle = new Vehicle();
            myVehicle.SetId(1);
            myVehicle.SetRegNumber("СВ 1234 АВ");
            myVehicle.SetDriverName("Петър Петров");
            myVehicle.SetStatus("Active");
            myVehicle.UpdatePosition(42.6977, 23.3219); 

            
            VehicleViewModel viewModel = new VehicleViewModel(myVehicle);

            
            MainWindow mainWindow = new MainWindow(viewModel);
            mainWindow.DisplayVehicle();
            mainWindow.Show();
        }
    }
}