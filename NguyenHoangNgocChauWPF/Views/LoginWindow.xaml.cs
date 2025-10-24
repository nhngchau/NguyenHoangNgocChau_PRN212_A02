using NguyenHoangNgocChauWPF.ViewModels;
using System.Windows;

namespace NguyenHoangNgocChauWPF.Views
{
    public partial class LoginWindow : Window
    {  
        private readonly LoginViewModel _vm;

        public LoginWindow()
        {
            InitializeComponent();
            _vm = new LoginViewModel();
            DataContext = _vm;

            _vm.CloseWindow = () => this.Close();
          
        }

    
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
         
            _vm.Password = PasswordBox.Password; 

        }
    }
}