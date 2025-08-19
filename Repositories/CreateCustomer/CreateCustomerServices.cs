using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateCustomer
{
    public class CreateCustomerServices : ICreateCustomerServices
    {
        private readonly IValidator<CreateCustomerRequest> validator;
        private readonly ICustomerRepository customerRepository;

        public CreateCustomerServices(IValidator<CreateCustomerRequest> validator, ICustomerRepository customerRepository)
        {
            this.validator = validator;
            this.customerRepository = customerRepository;
        }

        public void CreateCustomer(CreateCustomerRequest request)
        {
            validator.ValidateAndThrow(request);
            customerRepository.NewCustomer(new Customer
            {
                CustomerId = request.CustomerId,
                CompanyName = request.CompanyName,
                ContactName = request.ContactName,
                ContactTitle = request.ContactTitle,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                Phone = request.Phone,
                Fax = request.Fax
            });
        }
    }
}
