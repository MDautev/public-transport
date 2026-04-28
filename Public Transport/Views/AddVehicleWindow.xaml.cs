using PublicTransport.Models;
using PublicTransport.ViewModel;
using System.Windows;

namespace PublicTransport.Views
{
    public partial class AddVehicleWindow : Window
    {
        private VehicleViewModel _viewModel;

        public Vehicle Vehicle => _viewModel.CurrentVehicle;

        public AddVehicleWindow()
        {
            InitializeComponent();

            Vehicle newVehicle = new Vehicle();
            _viewModel = new VehicleViewModel(newVehicle);

            this.DataContext = _viewModel;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.AddToDatabase();

                MessageBox.Show("Превозното средство беше успешно добавено в базата данни!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Грешка при запис: {ex.Message}", "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
