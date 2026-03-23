using PublicTransport.ViewModel;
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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public MainWindow(UserViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;  // задаваме DataContext-а
        }
        public void DisplayError()
        {
            throw new Exception("Това е тестова грешка");
        }
    }
}