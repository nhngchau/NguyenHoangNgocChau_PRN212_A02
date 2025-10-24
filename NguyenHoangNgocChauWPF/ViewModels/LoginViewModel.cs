using BusinessObject;
using Repository; // Using Repository
using NguyenHoangNgocChauWPF.Helpers;
using NguyenHoangNgocChauWPF.Views;
using System;
using System.Threading.Tasks;
using System.Windows;
// using System.Windows.Controls; // Not needed if Password property is used
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        private string _password;
        public string Password // Assuming PasswordBox is handled or this is bound differently
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        public ICommand LoginCommand { get; }
        private readonly ICustomerRepository _customerRepository;
        public Action CloseWindow { get; set; } // Add this if missing

        public LoginViewModel()
        {
            _customerRepository = new CustomerRepository();
            // Pass parameter p to LoginAsync
            LoginCommand = new RelayCommand(LoginAsync, CanLogin);
        }

        // CanLogin should ideally check if Email/Password are not empty
        private bool CanLogin(object parameter) => true;

        // Add 'object parameter' even if not used directly here for consistency
        private async void LoginAsync(object parameter)
        {
            try
            {
                // Use helper methods if they exist, otherwise GetSetting is fine
                string adminEmail = AppConfigHelper.GetAdminEmail() ?? AppConfigHelper.GetSetting("AdminAccount:Email");
                string adminPassword = AppConfigHelper.GetAdminPassword() ?? AppConfigHelper.GetSetting("AdminAccount:Password");

                if (!string.IsNullOrEmpty(Email) && Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) && Password == adminPassword)
                {
                    MessageBox.Show("Logged in as Admin successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    OpenAdminWindow();
                    CloseWindow?.Invoke(); // Use the action to close
                    return;
                }

                Customer customer = null;
                // Capture Email and Password before Task.Run
                string currentEmail = Email;
                string currentPassword = Password;

                if (!string.IsNullOrEmpty(currentEmail) && !string.IsNullOrEmpty(currentPassword))
                {
                    customer = await Task.Run(() =>
                    {
                        return _customerRepository.Login(currentEmail, currentPassword);
                    });
                }

                if (customer != null)
                {
                    MessageBox.Show("Logged in successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                  
                    OpenCustomerDashboardWindow(customer); 
                    CloseWindow?.Invoke(); 
          
                    return;
                }

                MessageBox.Show("Incorrect email or password!", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenAdminWindow()
        {
            var adminWin = new AdminWindow();
            adminWin.Show();
        }

      
        private void OpenCustomerDashboardWindow(Customer customer)
        {
         
            var cusWin = new CustomerDashboardWindow(customer);
            
            cusWin.Show();
        }
      
    }
}