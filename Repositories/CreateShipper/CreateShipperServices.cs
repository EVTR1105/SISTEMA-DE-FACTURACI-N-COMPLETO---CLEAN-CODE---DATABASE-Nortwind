using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateShipper
{
    public class CreateShipperServices : ICreateShipperServices
    {
        private readonly IValidator<CreateShipperRequest> validator;
        private readonly IShipperRepository shipperRepository;

        public CreateShipperServices(IValidator<CreateShipperRequest> validator, IShipperRepository shipperRepository)
        {
            this.validator = validator;
            this.shipperRepository = shipperRepository;
        }

        public void CreateShipper(CreateShipperRequest request)
        {
            validator.ValidateAndThrow(request);
            shipperRepository.NewShipper(new Shipper
            {
                CompanyName = request.CompanyName,
                Phone = request.Phone
            });
        }
    }
}
