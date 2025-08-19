using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAllEmployees();
        void NewEmployee(Employee employee);
        void EditEmployee(Employee employeeUpdate);
        void DeleteEmployee(int employeeId);
    }
}
