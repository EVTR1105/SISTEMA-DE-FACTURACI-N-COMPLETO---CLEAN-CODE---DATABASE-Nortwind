using Northwind.CoreEntidades.Entidades;

public interface ICreateOrderService
{
    Order CreateOrder(CreateOrderRequest request);
}
