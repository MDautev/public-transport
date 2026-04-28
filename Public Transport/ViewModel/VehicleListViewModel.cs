using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using PublicTransport.Models;
using PublicTransport.Models.Database;
using PublicTransport.Views;

namespace PublicTransport.ViewModel
{
    public class VehicleListViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Vehicle> _vehicles;
        private Vehicle _selectedVehicle;

        public VehicleListViewModel()
        {
            LoadVehicles();
        }

        public ObservableCollection<Vehicle> Vehicles
        {
            get => _vehicles;
            set
            {
                _vehicles = value;
                OnPropertyChanged(nameof(Vehicles));
            }
        }

        public Vehicle SelectedVehicle
        {
            get => _selectedVehicle;
            set
            {
                _selectedVehicle = value;
                OnPropertyChanged(nameof(SelectedVehicle));
            }
        }

        public void LoadVehicles()
        {
            using (var context = new TransportDbContext())
            {
                var vehicles = context.Vehicles.ToList();
                Vehicles = new ObservableCollection<Vehicle>(vehicles);
            }
        }

        public void AddVehicle()
        {
            var addWindow = new AddVehicleWindow();
            addWindow.Owner = Application.Current.MainWindow;

            if (addWindow.ShowDialog() == true && addWindow.Vehicle != null)
            {
                using (var context = new TransportDbContext())
                {
                    context.Vehicles.Add(addWindow.Vehicle);
                    context.SaveChanges();
                }
                LoadVehicles();
                MessageBox.Show($"✅ Добавено: {addWindow.Vehicle.RegNumber}", "Успех");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}