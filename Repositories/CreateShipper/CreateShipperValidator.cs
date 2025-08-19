using FluentValidation;

namespace Northwind.Application.CreateShipper
{
    public class CreateShipperValidator : AbstractValidator<CreateShipperRequest>
    {
        public CreateShipperValidator()
        {
            RuleFor(s => s.CompanyName)
                .NotEmpty().WithMessage("El nombre de la compañía es obligatorio")
                .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres");

            RuleFor(s => s.Phone)
                .Matches(@"^\+?\d{1,15}$").WithMessage("El teléfono no es válido");
        }
    }
}
