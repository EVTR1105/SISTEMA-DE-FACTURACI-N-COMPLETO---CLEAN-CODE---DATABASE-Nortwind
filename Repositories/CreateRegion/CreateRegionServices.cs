using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateRegion
{
    public class CreateRegionServices : ICreateRegionServices
    {
        private readonly IValidator<CreateRegionRequest> validator;
        private readonly IRegionRepository regionRepository;

        public CreateRegionServices(IValidator<CreateRegionRequest> validator, IRegionRepository regionRepository)
        {
            this.validator = validator;
            this.regionRepository = regionRepository;
        }

        public void CreateRegion(CreateRegionRequest request)
        {
            validator.ValidateAndThrow(request);
            regionRepository.NewRegion(new Region
            {
                RegionDescription = request.RegionDescription
            });
        }
    }
}
