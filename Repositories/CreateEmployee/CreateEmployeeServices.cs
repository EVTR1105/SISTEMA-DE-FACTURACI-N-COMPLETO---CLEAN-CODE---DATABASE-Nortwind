using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateEmployee
{
    public class CreateEmployeeServices : ICreateEmployeeServices
    {
        private readonly IValidator<CreateEmployeeRequest> validator;
        private readonly IEmployeeRepository employeeRepository;

        public CreateEmployeeServices(IValidator<CreateEmployeeRequest> validator, IEmployeeRepository employeeRepository)
        {
            this.validator = validator;
            this.employeeRepository = employeeRepository;
        }

        public void CreateEmployee(CreateEmployeeRequest request)
        {
            validator.ValidateAndThrow(request);
            employeeRepository.NewEmployee(new Employee
            {
                LastName = request.LastName,
                FirstName = request.FirstName,
                Title = request.Title,
                TitleOfCourtesy = request.TitleOfCourtesy,
                BirthDate = request.BirthDate,
                HireDate = request.HireDate,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                HomePhone = request.HomePhone,
                Extension = request.Extension,
                Photo = request.Photo,
                Notes = request.Notes,
                ReportsTo = request.ReportsTo,
                PhotoPath = request.PhotoPath
            });
        }
    }
}
