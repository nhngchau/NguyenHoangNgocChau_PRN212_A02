using NguyenHoangNgocChauWPF.ViewModels;
using System.Windows;

namespace NguyenHoangNgocChauWPF.Views
{
    public partial class AddEditRoomWindow : Window
    {
        public AddEditRoomWindow(AddEditRoomViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
            viewModel.CloseWindow = () => this.Close();
        }
    }
}