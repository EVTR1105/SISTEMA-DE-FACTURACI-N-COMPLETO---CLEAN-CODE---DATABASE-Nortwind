using FluentValidation;

namespace Northwind.Application.CreateTerritory
{
    public class CreateTerritoryValidator : AbstractValidator<CreateTerritoryRequest>
    {
        public CreateTerritoryValidator()
        {
            RuleFor(t => t.territoryID)
                .NotEmpty().WithMessage("El ID del territorio es obligatorio")
                .MaximumLength(20).WithMessage("El ID no puede exceder 20 caracteres");

            RuleFor(t => t.TerritoryDescription)
                .NotEmpty().WithMessage("La descripción es obligatoria")
                .MaximumLength(50).WithMessage("La descripción no puede exceder 50 caracteres");

            RuleFor(t => t.RegionId)
                .GreaterThan(0).WithMessage("El ID de la región debe ser mayor a 0");
        }
    }
}
