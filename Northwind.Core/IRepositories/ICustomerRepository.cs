using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAllCustomers();
        void NewCustomer(Customer customer);
        void EditCustomer(Customer customerUpdate);
        void DeleteCustomer(string customerId);
        
           
    }
}
