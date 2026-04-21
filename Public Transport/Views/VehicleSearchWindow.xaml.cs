using System.Windows;
using PublicTransport.Models;
using PublicTransport.ViewModel;

namespace PublicTransport.Views
{
    public partial class VehicleSearchWindow : Window
    {
        private VehicleViewModel _viewModel;

        public VehicleSearchWindow()
        {
            InitializeComponent();

            
            _viewModel = new VehicleViewModel(new Vehicle());
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(textBoxSearchId.Text, out int searchId))
            {
                
                bool isFound = _viewModel.SearchInDatabase(searchId);

                if (isFound)
                {
                    
                    txtResult.Text = _viewModel.VehicleInfo;
                }
                else
                {
                    
                    txtResult.Text = $"ГРЕШКА: Превозно средство с ID {searchId} не съществува в базата данни!";
                }
            }
            else
            {
                MessageBox.Show("Моля, въведете валидно число за ID!", "Грешка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtResult.Text = "Невалидно ID.";
            }
        }
    }
}