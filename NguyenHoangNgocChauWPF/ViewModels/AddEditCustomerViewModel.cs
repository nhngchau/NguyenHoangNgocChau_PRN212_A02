using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using Repository;
using System;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class AddEditCustomerViewModel : BaseViewModel
    {
        private readonly ICustomerRepository _customerRepo;

     
        private Customer _currentCustomer;
        public Customer CurrentCustomer
        {
            get => _currentCustomer;
            set { _currentCustomer = value; OnPropertyChanged(); }
        }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public Action CloseWindow { get; set; }

    
        public AddEditCustomerViewModel()
        {
            Title = "Add New Customer";
            CurrentCustomer = new Customer { CustomerStatus = 1 }; 
            _customerRepo = new CustomerRepository();
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }
        public AddEditCustomerViewModel(Customer customerToEdit)
        {
            Title = "Update Customer";
            CurrentCustomer = customerToEdit; 
            _customerRepo = new CustomerRepository();
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(p => CloseWindow?.Invoke());
        }

        private bool CanSave(object p)
        {
            return CurrentCustomer != null &&
                   !string.IsNullOrEmpty(CurrentCustomer.EmailAddress) &&
                   !string.IsNullOrEmpty(CurrentCustomer.CustomerFullName);
        }

       
        private void Save(object p)
        {
            try
            {
                if (CurrentCustomer.CustomerID > 0)
                {
                    _customerRepo.UpdateCustomer(CurrentCustomer);
                }
                else
                {
                    
                    _customerRepo.AddCustomer(CurrentCustomer);
                }
                CloseWindow?.Invoke(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving customer: {ex.Message}");
            }
        }
    }
}