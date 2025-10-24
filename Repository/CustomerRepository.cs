using BusinessObject;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        public IEnumerable<Customer> GetCustomers()
            => CustomerDAO.Instance.GetCustomers();

        public Customer GetCustomerById(int id)
            => CustomerDAO.Instance.GetCustomerById(id);

        public void AddCustomer(Customer customer)
            => CustomerDAO.Instance.AddCustomer(customer);

        public void UpdateCustomer(Customer customer)
            => CustomerDAO.Instance.UpdateCustomer(customer);

        public void DeleteCustomer(int id)
            => CustomerDAO.Instance.DeleteCustomer(id);

        public Customer Login(string email, string password)
            => CustomerDAO.Instance.Login(email, password);
    }

}

