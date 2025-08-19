using FluentValidation;

public class CreateOrderDetailValidator : AbstractValidator<CreateOrderDetailRequest>
{
    public CreateOrderDetailValidator()
    {


        RuleFor(o => o.Quantity)
     .GreaterThan((short)0).WithMessage("Quantity debe ser mayor que 0.");

        RuleFor(o => o.UnitPrice)
            .GreaterThan(0).WithMessage("UnitPrice debe ser mayor que 0.");

        RuleFor(o => o.Discount)
            .InclusiveBetween(0, 1).WithMessage("Discount debe estar entre 0 y 1.");
    }
}
