namespace Northwind.Application.CreateProduct
{
    public class CreateProductRequest
    {
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public short UnitsInStock { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public string QuantityPerUnit { get; set; }
        public int UnitsOnOrder { get; set; }
    }
}
