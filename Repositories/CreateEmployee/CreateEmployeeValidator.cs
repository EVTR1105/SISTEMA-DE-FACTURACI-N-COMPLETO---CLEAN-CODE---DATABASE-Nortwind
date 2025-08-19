using FluentValidation;

namespace Northwind.Application.CreateEmployee
{
    public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeRequest>
    {
        public CreateEmployeeValidator()
        {
            RuleFor(e => e.LastName)
                 .NotEmpty().WithMessage("El apellido es obligatorio")
                 .MaximumLength(50).WithMessage("El apellido no puede exceder 50 caracteres");

            RuleFor(e => e.FirstName)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres");

            RuleFor(e => e.Title)
                .MaximumLength(50).WithMessage("El título no puede exceder 50 caracteres");

            RuleFor(e => e.TitleOfCourtesy)
                .MaximumLength(25).WithMessage("El título de cortesía no puede exceder 25 caracteres");

            RuleFor(e => e.BirthDate)
                .LessThan(DateTime.Now).WithMessage("La fecha de nacimiento debe ser anterior a hoy");

            RuleFor(e => e.HireDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha de contratación no puede ser futura");

            RuleFor(e => e.Address)
                .MaximumLength(100).WithMessage("La dirección no puede exceder 100 caracteres");

            RuleFor(e => e.City)
                .MaximumLength(50).WithMessage("La ciudad no puede exceder 50 caracteres");

            RuleFor(e => e.Region)
                .MaximumLength(50).WithMessage("La región no puede exceder 50 caracteres");

            RuleFor(e => e.PostalCode)
                .MaximumLength(20).WithMessage("El código postal no puede exceder 20 caracteres");

            RuleFor(e => e.Country)
                .MaximumLength(50).WithMessage("El país no puede exceder 50 caracteres");

            RuleFor(e => e.HomePhone)
                .Matches(@"^\+?\d{1,15}$").WithMessage("El teléfono no es válido");

            RuleFor(e => e.Extension)
                .MaximumLength(10).WithMessage("La extensión no puede exceder 10 caracteres");

            RuleFor(e => e.Photo)
                .NotNull().WithMessage("La foto es obligatoria");

            RuleFor(e => e.Notes)
                .MaximumLength(500).WithMessage("Las notas no pueden exceder 500 caracteres");
        }
    }
}
