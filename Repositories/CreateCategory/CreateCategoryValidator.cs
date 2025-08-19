using FluentValidation;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateCategory
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryValidator()
        {
            RuleFor(c => c.CategoryName)
               .NotEmpty().WithMessage("El nombre de la categoría es obligatorio")
               .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres");

            RuleFor(c => c.Description)
                .NotEmpty().WithMessage("La descripción es obligatoria")
                .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres");

            RuleFor(c => c.Picture)
                .NotNull().WithMessage("La imagen de la categoría es obligatoria");
        }
    }

}
