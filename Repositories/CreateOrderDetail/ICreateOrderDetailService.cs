using Northwind.CoreEntidades.Entidades;

public interface ICreateOrderDetailService
{
    void CreateOrderDetail(CreateOrderDetailRequest request);
    IEnumerable<CreateOrderDetailRequest> GetOrderDetailsList();
}
