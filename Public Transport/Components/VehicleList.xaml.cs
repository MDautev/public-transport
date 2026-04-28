using System.Windows;
using System.Windows.Controls;
using PublicTransport.Models;           
using PublicTransport.Views;           
using PublicTransport.Models.Database;  
using PublicTransport.ViewModel;

namespace PublicTransport.Components
{
    public partial class VehicleList : UserControl
    {
        private VehicleListViewModel _viewModel;

        public VehicleList()
        {
            InitializeComponent();
            _viewModel = new VehicleListViewModel();
            vehicleGrid.DataContext = _viewModel;

            if (AppSession.CurrentUser != null && AppSession.CurrentUser.Role == Models.UserRole.Passenger)
            {
                
                btnAdd.Visibility = Visibility.Collapsed;      
                btnDeleteMenu.Visibility = Visibility.Collapsed; 
                vehicleGrid.Columns.Last().Visibility = Visibility.Collapsed; 
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddVehicle();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var vehicle = button?.Tag as Vehicle;

            if (vehicle != null)
            {
                var editWindow = new VehicleEditWindow(vehicle);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    using (var context = new TransportDbContext())
                    {
                        context.Vehicles.Update(editWindow.Vehicle);
                        context.SaveChanges();
                    }
                    _viewModel.LoadVehicles(); 
                    MessageBox.Show($"✅ Редактирано: {editWindow.Vehicle.RegNumber}", "Успех");
                }
            }
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            
            string selectedStatus = ((ComboBoxItem)cmbStatusFilter.SelectedItem)?.Content.ToString();

            string lineText = txtLineFilter.Text;

            _viewModel.ApplyComplexFilter(selectedStatus, lineText);
        }

        private void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            cmbStatusFilter.SelectedIndex = 0;
            txtLineFilter.Text = string.Empty;

            _viewModel.ClearFilters();
        }

        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = vehicleGrid.SelectedItem as Vehicle;
            if (selected != null)
            {
                var repo = new VehicleRepositoryDb();
                bool success = repo.DeleteVehicle(selected.Id);

                if (success)
                {
                    _viewModel.LoadVehicles(); 
                    MessageBox.Show($"Превозно средство {selected.RegNumber} беше изтрито.");
                }
            }
            else
            {
                MessageBox.Show("Моля, изберете ред от таблицата първо.");
            }
        }

        private void DeleteBroken_Click(object sender, RoutedEventArgs e)
        {
            var repo = new VehicleRepositoryDb();
            int count = repo.DeleteByStatus("Broken");

            _viewModel.LoadVehicles();
            MessageBox.Show($"Изтрити бяха {count} аварирали превозни средства.");
        }

        private void DeleteNoGps_Click(object sender, RoutedEventArgs e)
        {
            var repo = new VehicleRepositoryDb();
            int count = repo.DeleteWithoutGps();

            _viewModel.LoadVehicles();
            MessageBox.Show($"Изтрити бяха {count} превозни средства без валиден GPS.");
        }

    }
}