using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

public class CreateCustomerDemographicsService : ICreateCustomerDemographicsService
{
    private readonly IValidator<CreateCustomerDemographicsRequest> validator;
    private readonly ICustomerDemographicsRepository repository;

    public CreateCustomerDemographicsService(IValidator<CreateCustomerDemographicsRequest> validator,
                                             ICustomerDemographicsRepository repository)
    {
        this.validator = validator;
        this.repository = repository;
    }

    public void CreateCustomerDemographics(CreateCustomerDemographicsRequest request)
    {
        validator.ValidateAndThrow(request);

        repository.NewCustomerDemographic(new CustomerDemographic
        {
            CustomerTypeId = request.CustomerTypeId,
            CustomerDesc = request.CustomerDesc
        });
    }

}
