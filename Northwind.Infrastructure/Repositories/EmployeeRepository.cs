using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly NorthwindContext northwindContext;

        public EmployeeRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return northwindContext.Employees.ToList();
        }

        public void NewEmployee(Employee employee)
        {
            var newEmployee = new Employee()
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Title = employee.Title,
                TitleOfCourtesy = employee.TitleOfCourtesy,
                BirthDate = employee.BirthDate,
                HireDate = employee.HireDate,
                Address = employee.Address,
                City = employee.City,
                Region = employee.Region,
                PostalCode = employee.PostalCode,
                Country = employee.Country,
                HomePhone = employee.HomePhone,
                Extension = employee.Extension,
                Photo = employee.Photo,
                Notes = employee.Notes,
                ReportsTo = employee.ReportsTo,
                PhotoPath = employee.PhotoPath
            };
            northwindContext.Employees.Add(newEmployee);
            northwindContext.SaveChanges();
        }

        public void EditEmployee(Employee employeeUpdate)
        {
            var employee = northwindContext.Employees.Find(employeeUpdate.EmployeeId);
            
                employee.FirstName = employeeUpdate.FirstName;
                employee.LastName = employeeUpdate.LastName;
                employee.Title = employeeUpdate.Title;
                employee.TitleOfCourtesy = employeeUpdate.TitleOfCourtesy;
                employee.BirthDate = employeeUpdate.BirthDate;
                employee.HireDate = employeeUpdate.HireDate;
                employee.Address = employeeUpdate.Address;
                employee.City = employeeUpdate.City;
                employee.Region = employeeUpdate.Region;
                employee.PostalCode = employeeUpdate.PostalCode;
                employee.Country = employeeUpdate.Country;
                employee.HomePhone = employeeUpdate.HomePhone;
                employee.Extension = employeeUpdate.Extension;
                employee.Photo = employeeUpdate.Photo;
                employee.Notes = employeeUpdate.Notes;
                employee.ReportsTo = employeeUpdate.ReportsTo;
                employee.PhotoPath = employeeUpdate.PhotoPath;

                northwindContext.SaveChanges();
            
        }

        public void DeleteEmployee(int employeeId)
        {
            var employeeDelete = northwindContext.Employees.Find(employeeId);
            
                northwindContext.Employees.Remove(employeeDelete);
                northwindContext.SaveChanges();
            
        }
    }
}
