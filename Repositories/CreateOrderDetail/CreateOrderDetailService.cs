using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

public class CreateOrderDetailService : ICreateOrderDetailService
{
    private readonly IValidator<CreateOrderDetailRequest> validator;
    private readonly IOrderDetailsRepository repository;
    public List<CreateOrderDetailRequest> orderDetailsList = new List<CreateOrderDetailRequest>();

    public CreateOrderDetailService(IValidator<CreateOrderDetailRequest> validator, IOrderDetailsRepository repository)
    {
        this.validator = validator;
        this.repository = repository;
    }

    public void CreateOrderDetail(CreateOrderDetailRequest request)
    {
        validator.ValidateAndThrow(request);

        var orderdetail = new OrderDetail
        {
            OrderId = request.OrderId,
            Productname = request.Productname,
            ProductId = request.ProductId,
            UnitPrice = request.UnitPrice,
            Quantity = request.Quantity,
            Discount = request.Discount
        };

        repository.AddToCart(orderdetail);
        
        
    }

    public IEnumerable<CreateOrderDetailRequest> GetOrderDetailsList()
    {

        return orderDetailsList.ToList();

    }
}
