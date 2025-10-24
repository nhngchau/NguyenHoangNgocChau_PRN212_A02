using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using Repository;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class AddEditRoomViewModel : BaseViewModel
    {
        private readonly IRoomRepository _roomRepo;

        private RoomInformation _currentRoom;
        public RoomInformation CurrentRoom
        {
            get => _currentRoom;
            set { _currentRoom = value; OnPropertyChanged(); }
        }

        public ObservableCollection<RoomType> RoomTypes { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public Action CloseWindow { get; set; }

        public AddEditRoomViewModel()
        {
            Title = "Add New Room";
            CurrentRoom = new RoomInformation { RoomStatus = 1 };
            _roomRepo = new RoomRepository();
            RoomTypes = new ObservableCollection<RoomType>(_roomRepo.GetRoomTypes());
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }

        public AddEditRoomViewModel(RoomInformation roomToEdit)
        {
            Title = "Update Room";
            CurrentRoom = roomToEdit; 
            _roomRepo = new RoomRepository();
            RoomTypes = new ObservableCollection<RoomType>(_roomRepo.GetRoomTypes());
            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }

        private void Save(object p)
        {
            try
            {
                if (CurrentRoom.RoomID > 0)
                {
                  
                    _roomRepo.UpdateRoom(CurrentRoom);
                }
                else
                {
                   
                    _roomRepo.AddRoom(CurrentRoom);
                }
                CloseWindow?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving room: {ex.Message}");
            }
        }
    }
}