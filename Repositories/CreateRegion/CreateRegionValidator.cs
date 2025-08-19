using FluentValidation;

namespace Northwind.Application.CreateRegion
{
    public class CreateRegionValidator : AbstractValidator<CreateRegionRequest>
    {
        public CreateRegionValidator()
        {
            RuleFor(r => r.RegionId)
      .NotNull().WithMessage("El Id es obligatorio")
      .GreaterThan(0).WithMessage("El Id debe ser mayor que 0");


            RuleFor(r => r.RegionDescription)
                           .NotEmpty().WithMessage("La descripción es obligatoria")
                           .MaximumLength(50).WithMessage("La descripción no puede exceder 50 caracteres");
        }
    }
}
