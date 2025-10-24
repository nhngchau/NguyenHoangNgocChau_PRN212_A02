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
    public class RoomViewModel : BaseViewModel
    {
        private readonly IRoomRepository _roomRepo;

        private ObservableCollection<RoomInformation> _rooms;
        public ObservableCollection<RoomInformation> Rooms
        {
            get => _rooms;
            set { _rooms = value; OnPropertyChanged(); }
        }

        private RoomInformation _selectedRoom;
        public RoomInformation SelectedRoom
        {
            get => _selectedRoom;
            set { _selectedRoom = value; OnPropertyChanged(); }
        }

        public ICommand LoadRoomsCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenUpdateWindowCommand { get; }
        public ICommand DeleteRoomCommand { get; }

        public RoomViewModel()
        {
            _roomRepo = new RoomRepository();
            Rooms = new ObservableCollection<RoomInformation>();

            LoadRoomsCommand = new RelayCommand(LoadRooms);
            DeleteRoomCommand = new RelayCommand(DeleteRoom, CanExecuteAction);
            OpenAddWindowCommand = new RelayCommand(OpenAddWindow);
            OpenUpdateWindowCommand = new RelayCommand(OpenUpdateWindow, CanExecuteAction);

            bool isInDesignMode = DesignerProperties.GetIsInDesignMode(new DependencyObject());
            if (!isInDesignMode)
            {
                LoadRooms(null);
            }
        }

        private bool CanExecuteAction(object p) => SelectedRoom != null;

        private void LoadRooms(object p)
        {
            Rooms.Clear();
            foreach (var room in _roomRepo.GetRooms())
            {
                Rooms.Add(room);
            }
        }

        private void OpenAddWindow(object p)
        {
            var addVM = new AddEditRoomViewModel();
            var addWindow = new AddEditRoomWindow(addVM);
            addWindow.ShowDialog();
            LoadRooms(null);
        }

        private void OpenUpdateWindow(object p)
        {
            var updateVM = new AddEditRoomViewModel(SelectedRoom);
            var addWindow = new AddEditRoomWindow(updateVM);
            addWindow.ShowDialog();
            LoadRooms(null);
        }

        private void DeleteRoom(object p)
        {
            if (MessageBox.Show("Are you sure?", "Delete Room",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                _roomRepo.DeleteRoom(SelectedRoom.RoomID);
                LoadRooms(null);
            }
        }
    }
}