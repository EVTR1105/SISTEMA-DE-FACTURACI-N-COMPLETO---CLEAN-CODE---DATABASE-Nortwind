using Northwind.CoreEntidades.Entidades;

public class CreateOrderDetailRequest:OrderDetail
{
    public int OrderId { get; set; }
    public string Productname { get; set; }
    public int ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public short Quantity { get; set; }
    public float Discount { get; set; }

}
