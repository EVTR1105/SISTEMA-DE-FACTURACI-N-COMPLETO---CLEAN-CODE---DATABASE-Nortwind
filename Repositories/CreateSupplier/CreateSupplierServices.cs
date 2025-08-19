using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateSupplier
{
    public class CreateSupplierServices : ICreateSupplierServices
    {
        private readonly IValidator<CreateSupplierRequest> validator;
        private readonly ISupplierRepository supplierRepository;

        public CreateSupplierServices(IValidator<CreateSupplierRequest> validator, ISupplierRepository supplierRepository)
        {
            this.validator = validator;
            this.supplierRepository = supplierRepository;
        }

        public void CreateSupplier(CreateSupplierRequest request)
        {
            validator.ValidateAndThrow(request);
            supplierRepository.NewSupplier(new Supplier
            {
                CompanyName = request.CompanyName,
                ContactName = request.ContactName,
                ContactTitle = request.ContactTitle,
                Address = request.Address,
                City = request.City,
                Region = request.Region,
                PostalCode = request.PostalCode,
                Country = request.Country,
                Phone = request.Phone,
                Fax = request.Fax,
                HomePage = request.HomePage
            });
        }
    }
}
