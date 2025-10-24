using BusinessObject;
using Repository;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class BookingHistoryViewModel : BaseViewModel
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly Customer _loggedInCustomer;

        
        public ICommand LoadMyBookingsCommand { get; }

        public BookingHistoryViewModel(Customer customer)
        {
            _loggedInCustomer = customer;
            _bookingRepo = new BookingRepository();

        }
        private void LoadBookings(object p)
        {
          
            var bookings = _bookingRepo.GetBookingsByCustomerId(_loggedInCustomer.CustomerID);
          
        }
    }
}