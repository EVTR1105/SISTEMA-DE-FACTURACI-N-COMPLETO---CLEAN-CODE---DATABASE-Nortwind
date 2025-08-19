using FluentValidation;

namespace Northwind.Application.CreateCustomer
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerRequest>
    {
        public CreateCustomerValidator()
        {
            RuleFor(c => c.CustomerId)
                 .NotEmpty().WithMessage("El ID del cliente es obligatorio")
                 .MaximumLength(5).WithMessage("El ID del cliente no puede exceder 5 caracteres");

            RuleFor(c => c.CompanyName)
                .NotEmpty().WithMessage("El nombre de la compañía es obligatorio")
                .MaximumLength(50).WithMessage("El nombre de la compañía no puede exceder 50 caracteres");

            RuleFor(c => c.ContactName)
                .MaximumLength(50).WithMessage("El nombre del contacto no puede exceder 50 caracteres");

            RuleFor(c => c.ContactTitle)
                .MaximumLength(50).WithMessage("El título del contacto no puede exceder 50 caracteres");

            RuleFor(c => c.Address)
                .MaximumLength(100).WithMessage("La dirección no puede exceder 100 caracteres");

            RuleFor(c => c.City)
                .MaximumLength(50).WithMessage("La ciudad no puede exceder 50 caracteres");

            RuleFor(c => c.Region)
                .MaximumLength(50).WithMessage("La región no puede exceder 50 caracteres");

            RuleFor(c => c.PostalCode)
                .MaximumLength(20).WithMessage("El código postal no puede exceder 20 caracteres");

            RuleFor(c => c.Country)
                .MaximumLength(50).WithMessage("El país no puede exceder 50 caracteres");

            RuleFor(c => c.Phone)
                .Matches(@"^\+?\d{1,15}$").WithMessage("El teléfono no es válido");

            RuleFor(c => c.Fax)
                .Matches(@"^\+?\d{1,15}$").When(c => !string.IsNullOrEmpty(c.Fax))
                .WithMessage("El fax no es válido");
        }
    }
}
