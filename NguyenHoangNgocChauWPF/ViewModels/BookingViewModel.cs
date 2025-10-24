using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using NguyenHoangNgocChauWPF.Views; 
using Repository;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class BookingViewModel : BaseViewModel
    {
      
        private readonly IBookingRepository _bookingRepo;

    
        private ObservableCollection<BookingReservation> _reservations;
        public ObservableCollection<BookingReservation> Reservations
        {
            get => _reservations;
            set { _reservations = value; OnPropertyChanged(); }
        }

        private BookingReservation _selectedReservation;
        public BookingReservation SelectedReservation
        {
            get => _selectedReservation;
            set { _selectedReservation = value; OnPropertyChanged(); }
        }

        public ICommand LoadBookingsCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenUpdateWindowCommand { get; }
        public ICommand DeleteBookingCommand { get; }

        public BookingViewModel()
        {
            _bookingRepo = new BookingRepository();
            Reservations = new ObservableCollection<BookingReservation>();

            LoadBookingsCommand = new RelayCommand(LoadBookings);
            OpenAddWindowCommand = new RelayCommand(OpenAddWindow);
            OpenUpdateWindowCommand = new RelayCommand(OpenUpdateWindow, CanEditDelete);
            DeleteBookingCommand = new RelayCommand(DeleteBooking, CanEditDelete);

            bool isInDesignMode = DesignerProperties.GetIsInDesignMode(new DependencyObject());
            if (!isInDesignMode)
            {
                LoadBookings(null);
            }
        }

        private bool CanEditDelete(object p) => SelectedReservation != null;

        private void LoadBookings(object p)
        {
            Reservations.Clear();
            foreach (var booking in _bookingRepo.GetBookingReservations())
            {
                Reservations.Add(booking);
            }
        }

        private void OpenAddWindow(object p)
        {
            var addVM = new AddEditBookingViewModel();
            var addWindow = new AddEditBookingWindow(addVM);
            addWindow.ShowDialog();
            LoadBookings(null);
        }

        private void OpenUpdateWindow(object p)
        {
            var updateVM = new AddEditBookingViewModel(SelectedReservation);
            var updateWindow = new AddEditBookingWindow(updateVM);
            updateWindow.ShowDialog();
            LoadBookings(null);
        }

        private void DeleteBooking(object p)
        {
            if (MessageBox.Show("Are you sure?", "Delete Booking",
               MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
            
                _bookingRepo.DeleteBooking(SelectedReservation.BookingReservationID);
                LoadBookings(null);
            }
        }
    }
}