using FluentValidation;

public class CreateCustomerDemographicsValidator : AbstractValidator<CreateCustomerDemographicsRequest>
{
    public CreateCustomerDemographicsValidator()
    {
        RuleFor(c => c.CustomerTypeId)
               .NotEmpty().WithMessage("El ID del tipo de cliente es obligatorio")
               .MaximumLength(10).WithMessage("El ID no puede exceder 10 caracteres");

        RuleFor(c => c.CustomerDesc)
            .MaximumLength(200).WithMessage("La descripción no puede exceder 200 caracteres");
    }
}
