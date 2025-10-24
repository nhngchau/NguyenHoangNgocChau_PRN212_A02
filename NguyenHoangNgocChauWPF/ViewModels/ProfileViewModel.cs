using BusinessObject;
using NguyenHoangNgocChauWPF.Helpers;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace NguyenHoangNgocChauWPF.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ICustomerRepository _customerRepo;

        private Customer _currentCustomer;
        public Customer CurrentCustomer
        {
            get => _currentCustomer;
          
            set { _currentCustomer = value; OnPropertyChanged(); }
        }

        public ICommand SaveProfileCommand { get; }

        public ProfileViewModel(Customer customer)
        {
            _customerRepo = new CustomerRepository();
            
            CurrentCustomer = _customerRepo.GetCustomerById(customer.CustomerID) ?? customer;

            SaveProfileCommand = new RelayCommand(SaveChanges, CanSaveChanges);
        }

        private bool CanSaveChanges(object p)
        {
            
            return CurrentCustomer != null &&
                   !string.IsNullOrEmpty(CurrentCustomer.CustomerFullName) &&
                   !string.IsNullOrEmpty(CurrentCustomer.EmailAddress);
        }

        private void SaveChanges(object p)
        {
            try
            {
                _customerRepo.UpdateCustomer(CurrentCustomer);
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
             
                CurrentCustomer = _customerRepo.GetCustomerById(CurrentCustomer.CustomerID);
            }
        }
    }
}
