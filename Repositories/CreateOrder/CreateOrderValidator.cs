using FluentValidation;

public class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderValidator()
    {
        RuleFor(o => o.CustomerId)
    .NotEmpty().WithMessage("El ID del cliente es obligatorio")
    .MaximumLength(5).WithMessage("El ID del cliente no puede exceder 5 caracteres");

        RuleFor(o => o.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del empleado debe ser mayor a 0");

        RuleFor(o => o.OrderDate)
            .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha de orden no puede ser futura");

        RuleFor(o => o.RequiredDate)
            .GreaterThan(o => o.OrderDate)
            .WithMessage("La fecha requerida debe ser posterior a la fecha de orden");

        RuleFor(o => o.ShippedDate)
            .GreaterThanOrEqualTo(o => o.OrderDate)
            .When(o => o.ShippedDate.HasValue) // solo valida si hay valor
            .WithMessage("La fecha de envío debe ser posterior o igual a la fecha de orden");

    }
}
