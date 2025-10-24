using NguyenHoangNgocChauWPF.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace NguyenHoangNgocChauWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
        }
    }

}
