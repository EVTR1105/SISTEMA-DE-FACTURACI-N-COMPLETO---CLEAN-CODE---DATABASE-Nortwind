using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

public class CreateOrderService : ICreateOrderService
{
    private readonly IValidator<CreateOrderRequest> validator;
    private readonly IOrderRepository repository;
    private readonly NorthwindContext northwindContext;

    public CreateOrderService(IValidator<CreateOrderRequest> validator, IOrderRepository repository,NorthwindContext northwindContext)
    {
        this.validator = validator;
        this.repository = repository;
        this.northwindContext = northwindContext;
    }

    public Order CreateOrder(CreateOrderRequest request)
    {
        validator.ValidateAndThrow(request);

        var order = new Order
        {
            CustomerId = request.CustomerId.ToString(), 
            EmployeeId = request.EmployeeId,
            OrderDate = request.OrderDate,
            RequiredDate = request.RequiredDate,
            ShippedDate = request.ShippedDate,
            ShipVia = request.ShipVia,
            Freight = request.Freight,
            ShipName = request.ShipName,
            ShipAddress = request.ShipAddress,
            ShipCity = request.ShipCity,
            ShipRegion = request.ShipRegion,
            ShipPostalCode = request.ShipPostalCode,
            ShipCountry = request.ShipCountry,

        };
        repository.NewOrder(order);
        northwindContext.SaveChanges();
        return order;
        
}
    
}

