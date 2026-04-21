using PublicTransport.ViewModel;
using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PublicTransport
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(VehicleViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
        private void OpenLogWindow_Click(object sender, RoutedEventArgs e)
        {
            LogWindow logWindow = new LogWindow();
            logWindow.ShowDialog();
        }

        public void DisplayVehicle()
        {
        }

        public void DisplayError()
        {
        }
    }
}