using FluentValidation;

namespace Northwind.Application.CreateSupplier
{
    public class CreateSupplierValidator : AbstractValidator<CreateSupplierRequest>
    {
        public CreateSupplierValidator()
        {
            RuleFor(s => s.CompanyName)
     .NotEmpty().WithMessage("El nombre de la compañía es obligatorio")
     .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres");

            RuleFor(s => s.ContactName)
                .NotEmpty().WithMessage("El nombre del contacto es obligatorio")
                .MaximumLength(50).WithMessage("El nombre del contacto no puede exceder 50 caracteres");

            RuleFor(s => s.ContactTitle)
                .NotEmpty().WithMessage("El título del contacto es obligatorio")
                .MaximumLength(50).WithMessage("El título del contacto no puede exceder 50 caracteres");

            RuleFor(s => s.Address)
                .NotEmpty().WithMessage("La dirección es obligatoria")
                .MaximumLength(100).WithMessage("La dirección no puede exceder 100 caracteres");

            RuleFor(s => s.City)
                .NotEmpty().WithMessage("La ciudad es obligatoria")
                .MaximumLength(50).WithMessage("La ciudad no puede exceder 50 caracteres");

            RuleFor(s => s.Region)
                .NotEmpty().WithMessage("La región es obligatoria")
                .MaximumLength(50).WithMessage("La región no puede exceder 50 caracteres");

            RuleFor(s => s.PostalCode)
                .NotEmpty().WithMessage("El código postal es obligatorio")
                .MaximumLength(20).WithMessage("El código postal no puede exceder 20 caracteres");

            RuleFor(s => s.Country)
                .NotEmpty().WithMessage("El país es obligatorio")
                .MaximumLength(50).WithMessage("El país no puede exceder 50 caracteres");

            RuleFor(s => s.Phone)
                .NotEmpty().WithMessage("El teléfono es obligatorio")
                .Matches(@"^\+?\d{1,15}$").WithMessage("El teléfono no es válido");

            RuleFor(s => s.Fax)
                .MaximumLength(50).WithMessage("El fax no puede exceder 50 caracteres")
                .Matches(@"^\+?\d{1,15}$").When(s => !string.IsNullOrEmpty(s.Fax))
                .WithMessage("El fax no es válido");

            RuleFor(s => s.HomePage)
                .NotEmpty().WithMessage("La página web es obligatoria")
                .MaximumLength(200).WithMessage("La página web no puede exceder 200 caracteres");

        }
    }
}