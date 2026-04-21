using System.Windows;
using PublicTransport.ViewModel;

namespace PublicTransport
{
    public partial class LogWindow : Window
    {
        private LogViewModel _viewModel;

        public LogWindow()
        {
            InitializeComponent();
            _viewModel = new LogViewModel();
            this.DataContext = _viewModel;
        }
    }
}