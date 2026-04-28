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

        private List<Vehicle> _allVehiclesFromDb;

        public VehicleListViewModel()
        {

            using (var context = new TransportDbContext())
            {
                context.Database.EnsureCreated();
            }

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
                _allVehiclesFromDb = context.Vehicles.ToList();
                Vehicles = new ObservableCollection<Vehicle>(_allVehiclesFromDb);
            }
        }

        public void ApplyComplexFilter(string statusFilter, string lineFilterText)
        {
            // 1. Започваме с пълния списък от базата данни
            var query = _allVehiclesFromDb.AsEnumerable();

            if (statusFilter != "Всички статуси" && !string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(v => v.Status != null && v.Status.ToLower() == statusFilter.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(lineFilterText))
            {
                if (int.TryParse(lineFilterText.Trim(), out int lineId))
                {
                    query = query.Where(v => v.LineId == lineId);
                }
            }

            var finalResult = query.OrderBy(v => v.LineId).ThenBy(v => v.Id).ToList();
            Vehicles = new ObservableCollection<Vehicle>(finalResult);
        }

        public void ClearFilters()
        {
            Vehicles = new ObservableCollection<Vehicle>(_allVehiclesFromDb.OrderBy(v => v.Id).ToList());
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