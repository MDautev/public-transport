using PublicTransport.Models;
using System.Windows;

namespace PublicTransport.Views
{
    public partial class AddVehicleWindow : Window
    {
        public Vehicle Vehicle { get; private set; }

        public AddVehicleWindow()
        {
            InitializeComponent();
            Vehicle = new Vehicle();
            this.DataContext = Vehicle;  
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(Vehicle.RegNumber))
                {
                    MessageBox.Show("Моля, въведете регистрационен номер!",
                        "Грешка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Vehicle.LastUpdate = DateTime.Now;

                DialogResult = true;
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Грешка: {ex.Message}",
                    "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}