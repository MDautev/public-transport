using System;
using System.Windows;
using System.Windows.Controls;
using PublicTransport.ViewModel; 

namespace PublicTransport
{
    public partial class MainWindow : Window
    {
        private VehicleViewModel _viewModel;

        public MainWindow(VehicleViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
        }

        public void DisplayVehicle()
        {
            TextBlock textBlock = new TextBlock();
            textBlock.Text = _viewModel.VehicleInfo;
            textBlock.FontSize = 16;
            textBlock.Margin = new Thickness(20);

            this.Content = textBlock;
        }

        
        public void DisplayError()
        {
            throw new Exception("КРИТИЧНА ГРЕШКА: Връзката с превозното средство е изгубена!");
        }
    }
}