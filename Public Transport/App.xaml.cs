using PublicTransport.Models.Database;
using PublicTransport.Views;
using System.Windows;

namespace PublicTransport
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            using (var context = new TransportDbContext())
            {
                context.Database.EnsureCreated();
            }

            var loginWindow = new LoginWindow();
            bool? loginResult = loginWindow.ShowDialog();

            if (loginResult == true)
            {
                this.ShutdownMode = ShutdownMode.OnLastWindowClose;

                var window = new MainWindow(); 
                window.Show();
            }
            else
            {
                
                this.Shutdown();
            }
        }
    }
}