using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using NguyenHoangNgocChauWPF.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class CustomerDashboardViewModel : BaseViewModel
    {
        private Customer _loggedInCustomer;
        public Customer LoggedInCustomer
        {
            get => _loggedInCustomer;
            set { _loggedInCustomer = value; OnPropertyChanged(); }
        }

        private string _windowTitle;
        public string WindowTitle
        {
            get => _windowTitle;
            set { _windowTitle = value; OnPropertyChanged(); }
        }

        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ICommand ShowProfileCommand { get; }
        public ICommand ShowBookingsCommand { get; }
        public ICommand LogoutCommand { get; }
        public Action CloseWindow { get; set; }

        public CustomerDashboardViewModel(Customer customer)
        {
            LoggedInCustomer = customer;
            WindowTitle = $"Welcome, {LoggedInCustomer.CustomerFullName}";

            ShowProfileCommand = new RelayCommand(p => CurrentView = new ProfileViewModel(LoggedInCustomer));
            ShowBookingsCommand = new RelayCommand(ShowBookingHistory);
            LogoutCommand = new RelayCommand(Logout); 

            CurrentView = new ProfileViewModel(LoggedInCustomer);
        }

        private void ShowBookingHistory(object p)
        {
            CurrentView = new BookingHistoryViewModel(LoggedInCustomer);
        }

        
        private void Logout(object p)
        {
           
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

       
            CloseWindow?.Invoke();
        }
    }
}