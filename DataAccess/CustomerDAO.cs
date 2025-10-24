using BusinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
    {
        public class CustomerDAO
        {
            private static CustomerDAO instance = null;
            private static readonly object instanceLock = new object();
            public static CustomerDAO Instance
            {
                get
                {
                    lock (instanceLock)
                    {
                        if (instance == null)
                        {
                            instance = new CustomerDAO();
                        }
                        return instance;
                    }
                }
            }

            public IEnumerable<Customer> GetCustomers()
            {
                using var context = new FUMiniHotelContext();
                return context.Customers.ToList();
            }

            public Customer? GetCustomerById(int id)
            {
                using var context = new FUMiniHotelContext();
                return context.Customers.FirstOrDefault(c => c.CustomerID == id);
            }

            public void AddCustomer(Customer customer)
            {
                using var context = new FUMiniHotelContext();
                context.Customers.Add(customer);
                context.SaveChanges();
            }

            public void UpdateCustomer(Customer customer)
            {
                using var context = new FUMiniHotelContext();
                context.Customers.Update(customer);
                context.SaveChanges();
            }

            public void DeleteCustomer(int id)
            {
                using var context = new FUMiniHotelContext();
                var customer = context.Customers.FirstOrDefault(c => c.CustomerID == id);
                if (customer != null)
                {
                    context.Customers.Remove(customer);
                    context.SaveChanges();
                }
            }


            public Customer? GetByEmail(string email)
            {
                using var context = new FUMiniHotelContext();
                return context.Customers.FirstOrDefault(c => c.EmailAddress == email);
            }

            public Customer? Login(string email, string password)
            {
                using var context = new FUMiniHotelContext();
                return context.Customers.FirstOrDefault(c => c.EmailAddress == email && c.Password == password);
            }
        }
    
} 
