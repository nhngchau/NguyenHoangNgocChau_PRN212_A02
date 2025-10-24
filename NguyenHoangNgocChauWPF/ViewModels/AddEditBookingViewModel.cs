using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class AddEditBookingViewModel : BaseViewModel
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly ICustomerRepository _customerRepo;
        private readonly IRoomRepository _roomRepo;

        // --- Data for ComboBoxes ---
        public ObservableCollection<Customer> Customers { get; set; }
        public ObservableCollection<RoomInformation> AvailableRooms { get; set; }

        // --- Currently selected items for adding details ---
        private RoomInformation _selectedRoomToAdd;
        public RoomInformation SelectedRoomToAdd
        {
            get => _selectedRoomToAdd;
            set { _selectedRoomToAdd = value; OnPropertyChanged(); }
        }
        private DateTime _startDate = DateTime.Today;
        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); RecalculateTotal(); }
        }
        private DateTime _endDate = DateTime.Today.AddDays(1);
        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); RecalculateTotal(); }
        }

        // --- Booking Information ---
        private BookingReservation _currentBooking;
        public BookingReservation CurrentBooking
        {
            get => _currentBooking;
            set { _currentBooking = value; OnPropertyChanged(); }
        }

        // --- Booking Details (Rooms in this booking) ---
        public ObservableCollection<BookingDetail> BookingDetails { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public ICommand AddRoomDetailCommand { get; }
        public ICommand RemoveRoomDetailCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public Action CloseWindow { get; set; }

        // Constructor for "Add New"
        public AddEditBookingViewModel()
        {
            Title = "Add New Booking";
            _bookingRepo = new BookingRepository();
            _customerRepo = new CustomerRepository();
            _roomRepo = new RoomRepository();

            CurrentBooking = new BookingReservation { BookingDate = DateTime.Today, BookingStatus = 1 }; // Default values
            BookingDetails = new ObservableCollection<BookingDetail>();

            LoadReferenceData();

            AddRoomDetailCommand = new RelayCommand(AddRoomDetail, CanAddRoomDetail);
            RemoveRoomDetailCommand = new RelayCommand(RemoveRoomDetail);
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }

        // Constructor for "Update" (More complex, handle loading details)
        public AddEditBookingViewModel(BookingReservation bookingToEdit)
        {
            Title = "Update Booking";
            _bookingRepo = new BookingRepository();
            _customerRepo = new CustomerRepository();
            _roomRepo = new RoomRepository();

            // IMPORTANT: Need to load the full object again to ensure details are present if lazy loading is off
            // This assumes a GetBookingById method exists in the DAO/Repo
            // CurrentBooking = _bookingRepo.GetBookingById(bookingToEdit.BookingReservationID); 
            CurrentBooking = bookingToEdit; // Assume details are already loaded for now

            // Initialize BookingDetails from the existing booking
            BookingDetails = new ObservableCollection<BookingDetail>(CurrentBooking.BookingDetails);

            LoadReferenceData();

            AddRoomDetailCommand = new RelayCommand(AddRoomDetail, CanAddRoomDetail);
            RemoveRoomDetailCommand = new RelayCommand(RemoveRoomDetail);
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }

        private void LoadReferenceData()
        {
            Customers = new ObservableCollection<Customer>(_customerRepo.GetCustomers());
            // Only load available rooms (Status = 1)
            AvailableRooms = new ObservableCollection<RoomInformation>(_roomRepo.GetRooms().Where(r => r.RoomStatus == 1));
        }

        private bool CanAddRoomDetail(object p)
        {
            return SelectedRoomToAdd != null && EndDate > StartDate &&
                   // Prevent adding the same room twice
                   !BookingDetails.Any(bd => bd.RoomID == SelectedRoomToAdd.RoomID);
        }

        private void AddRoomDetail(object p)
        {
            var newDetail = new BookingDetail
            {
                RoomID = SelectedRoomToAdd.RoomID,
                Room = SelectedRoomToAdd, // Link the Room object for display
                StartDate = this.StartDate,
                EndDate = this.EndDate,
                ActualPrice = SelectedRoomToAdd.RoomPricePerDay
            };
            BookingDetails.Add(newDetail);
            RecalculateTotal();
            SelectedRoomToAdd = null; // Reset selection
        }

        private void RemoveRoomDetail(object parameter)
        {
            if (parameter is BookingDetail detailToRemove)
            {
                BookingDetails.Remove(detailToRemove);
                RecalculateTotal();
            }
        }

        private void RecalculateTotal()
        {
            decimal total = 0;
            foreach (var detail in BookingDetails)
            {
                int numberOfDays = (detail.EndDate - detail.StartDate).Days;
                if (numberOfDays < 1) numberOfDays = 1; // Minimum 1 day charge
                total += (detail.ActualPrice ?? 0) * numberOfDays;
            }
            CurrentBooking.TotalPrice = total;
            OnPropertyChanged(nameof(CurrentBooking)); // Notify UI that TotalPrice changed
        }

        private bool CanSave(object p)
        {
            return CurrentBooking.CustomerID > 0 && // Must select a customer
                   BookingDetails.Count > 0; // Must add at least one room
        }

        private void Save(object p)
        {
            try
            {
                // Assign the details collection to the main booking object
                CurrentBooking.BookingDetails = BookingDetails.ToList();
                RecalculateTotal(); // Ensure total is up-to-date

                if (CurrentBooking.BookingReservationID > 0)
                {
                    _bookingRepo.UpdateBooking(CurrentBooking);
                }
                else
                {
                    _bookingRepo.AddBooking(CurrentBooking);
                }
                CloseWindow?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving booking: {ex.Message}");
            }
        }
    }
}
