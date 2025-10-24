using Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        private readonly IRoomRepository _roomRepo;
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}