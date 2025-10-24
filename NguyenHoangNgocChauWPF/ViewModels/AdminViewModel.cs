using NguyenHoangNgocChauWPF.Helpers;
using NguyenHoangNgocChauWPF.Views;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ICommand ShowCustomersCommand { get; }
        public ICommand ShowRoomsCommand { get; }

     
        public ICommand ShowBookingsCommand { get; }
        public ICommand LogoutCommand { get; }
        public Action CloseWindow { get; set; }

        public AdminViewModel()
        {
            ShowCustomersCommand = new RelayCommand(p => CurrentView = new CustomerViewModel());
            ShowRoomsCommand = new RelayCommand(p => CurrentView = new RoomViewModel());

           
            ShowBookingsCommand = new RelayCommand(p => CurrentView = new BookingViewModel());

         
            CurrentView = new CustomerViewModel();
        }
        private void Logout(object p)
        {
           
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

         
            CloseWindow?.Invoke();
        }
    }
}