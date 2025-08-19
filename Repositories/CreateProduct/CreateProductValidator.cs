using FluentValidation;

namespace Northwind.Application.CreateProduct
{
    public class CreateProductValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductValidator()
        {
            RuleFor(p => p.ProductName)
                .NotEmpty().WithMessage("El nombre del producto es obligatorio")
                .MaximumLength(50).WithMessage("El nombre no puede exceder 50 caracteres");

            RuleFor(p => p.QuantityPerUnit)
                .MaximumLength(20).WithMessage("La cantidad por unidad no puede exceder 20 caracteres");

            RuleFor(p => p.UnitPrice)
                .GreaterThan(0).WithMessage("El precio unitario debe ser mayor que 0");

            RuleFor(p => (int)p.UnitsInStock)
    .GreaterThanOrEqualTo(0).WithMessage("Las unidades en stock deben ser >= 0");


            RuleFor(p => p.UnitsOnOrder)
                .GreaterThanOrEqualTo(0).WithMessage("Las unidades en pedido deben ser >= 0");

            
        }
    }
}
