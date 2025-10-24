using NguyenHoangNgocChauWPF.ViewModels;
using System.Windows;
using System.Windows.Input; // Cần thiết cho các sự kiện như Log Out, quản lý cửa sổ

namespace NguyenHoangNgocChauWPF.Views
{
    // Đảm bảo tên Class này khớp với tên tệp XAML của bạn (ví dụ: AdminWindow)
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            this.DataContext = new AdminViewModel();
        }

      
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            this.Close();
        }

    }
}