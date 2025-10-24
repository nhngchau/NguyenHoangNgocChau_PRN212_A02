using BusinessObject; 
using NguyenHoangNgocChauWPF.ViewModels; 
using System.Windows; 
namespace NguyenHoangNgocChauWPF.Views
{

    public partial class CustomerDashboardWindow : Window
    {

        public CustomerDashboardWindow(Customer loggedInCustomer)
        {
            InitializeComponent();

            
            var viewModel = new CustomerDashboardViewModel(loggedInCustomer);

          
            this.DataContext = viewModel;

       
            viewModel.CloseWindow = () => this.Close();
        }
    }
}