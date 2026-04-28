using System;
using System.Windows;
using PublicTransport.Models;
using System.Windows.Controls;

namespace PublicTransport.Views
{
    public partial class VehicleEditWindow : Window
    {
        public Vehicle Vehicle { get; private set; }
        public bool IsSaved { get; private set; }

        public VehicleEditWindow(Vehicle vehicle)
        {
            InitializeComponent();
            Vehicle = vehicle;
            LoadData();
            Title = $"Редактиране на {vehicle.RegNumber}";
        }

        private void LoadData()
        {
            IdText.Text = Vehicle.Id.ToString();

            RegNumberBox.Text = Vehicle.RegNumber;
            LineIdBox.Text = Vehicle.LineId.ToString();
            DriverNameBox.Text = Vehicle.DriverName;
            LatitudeBox.Text = Vehicle.CurrentLatitude.ToString("F6");
            LongitudeBox.Text = Vehicle.CurrentLongitude.ToString("F6");
            LastUpdateText.Text = Vehicle.LastUpdate.ToString("yyyy-MM-dd HH:mm:ss");

            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content.ToString() == Vehicle.Status)
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveData()
        {
            Vehicle.RegNumber = RegNumberBox.Text;

            if (int.TryParse(LineIdBox.Text, out int lineId))
                Vehicle.LineId = lineId;

            Vehicle.DriverName = DriverNameBox.Text;

            if (StatusBox.SelectedItem is ComboBoxItem selectedStatus)
                Vehicle.Status = selectedStatus.Content.ToString();

            if (double.TryParse(LatitudeBox.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double lat))
                Vehicle.CurrentLatitude = lat;

            if (double.TryParse(LongitudeBox.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double lon))
                Vehicle.CurrentLongitude = lon;

            Vehicle.LastUpdate = DateTime.Now;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveData();
                IsSaved = true;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Грешка при запис: {ex.Message}", "Грешка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsSaved = false;
            DialogResult = false;
            Close();
        }
    }
}