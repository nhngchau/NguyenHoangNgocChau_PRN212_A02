using BusinessObject;
using NguyenHoangNgocChauWPF.Views;
using NguyenHoangNgocChauWPF.Helpers;
using Repository;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel; 

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class CustomerViewModel : BaseViewModel
    {
        private ICustomerRepository _customerRepo;
        private ObservableCollection<Customer> _customers;
        private Customer _selectedCustomer;
        private string _searchKeyword;

        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set { _customers = value; OnPropertyChanged(); }
        }

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set { _selectedCustomer = value; OnPropertyChanged(); }
        }

        public string SearchKeyword
        {
            get => _searchKeyword;
            set { _searchKeyword = value; OnPropertyChanged(); }
        }

        public ICommand LoadCustomersCommand { get; }
        public ICommand OpenAddWindowCommand { get; }
        public ICommand OpenUpdateWindowCommand { get; }
        public ICommand DeleteCustomerCommand { get; }
        public ICommand SearchCommand { get; }

        public CustomerViewModel()
        {
            _customerRepo = new CustomerRepository();
            Customers = new ObservableCollection<Customer>();

            LoadCustomersCommand = new RelayCommand(LoadCustomers);
            DeleteCustomerCommand = new RelayCommand(DeleteCustomer, CanExecuteAction);
            OpenAddWindowCommand = new RelayCommand(OpenAddWindow);
            OpenUpdateWindowCommand = new RelayCommand(OpenUpdateWindow, CanExecuteAction);
            SearchCommand = new RelayCommand(SearchCustomer);

            bool isInDesignMode = DesignerProperties.GetIsInDesignMode(new DependencyObject());
            if (!isInDesignMode)
            {
          
                LoadCustomers(null);
            }
        }


        private void LoadCustomers(object p)
        {
            Customers.Clear();
            foreach (var customer in _customerRepo.GetCustomers())
            {
                Customers.Add(customer);
            }
        }

        private void SearchCustomer(object p)
        {
            Customers.Clear();
            if (string.IsNullOrWhiteSpace(SearchKeyword))
            {
                LoadCustomers(null);
                return;
            }

            var allCustomers = _customerRepo.GetCustomers();
            var filtered = allCustomers.Where(c =>
                c.CustomerFullName.Contains(SearchKeyword, System.StringComparison.OrdinalIgnoreCase) ||
                c.EmailAddress.Contains(SearchKeyword, System.StringComparison.OrdinalIgnoreCase));

            foreach (var customer in filtered)
            {
                Customers.Add(customer);
            }
        }

        private bool CanExecuteAction(object p)
        {
            return SelectedCustomer != null;
        }

        private void OpenAddWindow(object p)
        {
            var addVM = new AddEditCustomerViewModel();
            var addWindow = new AddEditCustomerWindow(addVM);
            addWindow.ShowDialog();
            LoadCustomers(null);
        }

        private void OpenUpdateWindow(object p)
        {
            var updateVM = new AddEditCustomerViewModel(SelectedCustomer);
            var updateWindow = new AddEditCustomerWindow(updateVM);
            updateWindow.ShowDialog();
            LoadCustomers(null);
        }

        private void DeleteCustomer(object p)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                _customerRepo.DeleteCustomer(SelectedCustomer.CustomerID);
                LoadCustomers(null);
            }
        }
    }
}