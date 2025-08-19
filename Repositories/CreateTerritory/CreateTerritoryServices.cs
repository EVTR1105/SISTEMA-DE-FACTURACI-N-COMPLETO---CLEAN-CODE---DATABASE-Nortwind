using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateTerritory
{
    public class CreateTerritoryServices : ICreateTerritoryServices
    {
        private readonly IValidator<CreateTerritoryRequest> validator;
        private readonly ITerritoryRepository territoryRepository;

        public CreateTerritoryServices(IValidator<CreateTerritoryRequest> validator, ITerritoryRepository territoryRepository)
        {
            this.validator = validator;
            this.territoryRepository = territoryRepository;
        }

        public void CreateTerritory(CreateTerritoryRequest request)
        {
            validator.ValidateAndThrow(request);
            territoryRepository.NewTerritory(new Territory
            {
                TerritoryDescription = request.TerritoryDescription,
                RegionId = request.RegionId
            });
        }
    }
}
