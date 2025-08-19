using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application
{
    public class CustomerRepository : ICustomerRepository 
    {
        private readonly NorthwindContext northwindContext;

        public CustomerRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Customer> GetAllCustomers()
        {
            return northwindContext.Customers.ToList();
        }

        public void NewCustomer(Customer customer)
        {
            var newCustomer = new Customer()
            {
                CustomerId = customer.CustomerId,
                CompanyName = customer.CompanyName,
                ContactName = customer.ContactName,
                ContactTitle = customer.ContactTitle,
                Address = customer.Address,
                City = customer.City,
                Region = customer.Region,
                PostalCode = customer.PostalCode,
                Country = customer.Country,
                Phone = customer.Phone,
                Fax = customer.Fax
            };

            northwindContext.Customers.Add(newCustomer);
            northwindContext.SaveChanges();
        }

        public void EditCustomer(Customer customerUpdate)
        {
            var customer = northwindContext.Customers.Find(customerUpdate.CustomerId);
            
            
                customer.CompanyName = customerUpdate.CompanyName;
                customer.ContactName = customerUpdate.ContactName;
                customer.ContactTitle = customerUpdate.ContactTitle;
                customer.Address = customerUpdate.Address;
                customer.City = customerUpdate.City;
                customer.Region = customerUpdate.Region;
                customer.PostalCode = customerUpdate.PostalCode;
                customer.Country = customerUpdate.Country;
                customer.Phone = customerUpdate.Phone;
                customer.Fax = customerUpdate.Fax;

                northwindContext.SaveChanges();
            
        }

        public void DeleteCustomer(string customerId)
        {
            var customerDelete = northwindContext.Customers.Find(customerId);
           
                northwindContext.Customers.Remove(customerDelete);
                northwindContext.SaveChanges();
            
        }
    }
}
