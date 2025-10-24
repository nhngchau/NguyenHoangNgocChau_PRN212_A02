using NguyenHoangNgocChauWPF.ViewModels; 
using System.Windows;

namespace NguyenHoangNgocChauWPF.Views
{
    public partial class AddEditCustomerWindow : Window
    {
        
        public AddEditCustomerWindow(AddEditCustomerViewModel viewModel)
        {
            InitializeComponent();
   
           this.DataContext = viewModel;
            
    
            viewModel.CloseWindow = () => this.Close();
        }
    }
}