using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class ProductRepository : IProductRepository
    {
        private readonly NorthwindContext northwindContext;

        public ProductRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return northwindContext.Products.ToList();
        }

        public void NewProduct(Product product)
        {
            var newProduct = new Product()
            {
                ProductName = product.ProductName,
                SupplierId = product.SupplierId,
                CategoryId = product.CategoryId,
                QuantityPerUnit = product.QuantityPerUnit,
                UnitPrice = product.UnitPrice,
                UnitsInStock = product.UnitsInStock
            };
            northwindContext.Products.Add(newProduct);
            northwindContext.SaveChanges();
        }

        public void EditProduct(Product productUpdate)
        {
            var product = northwindContext.Products.Find(productUpdate.ProductId);

            product.ProductName = productUpdate.ProductName;
            product.SupplierId = productUpdate.SupplierId;
            product.CategoryId = productUpdate.CategoryId;
            product.QuantityPerUnit = productUpdate.QuantityPerUnit;
            product.UnitPrice = productUpdate.UnitPrice;
            product.UnitsInStock = productUpdate.UnitsInStock;

            northwindContext.SaveChanges();
        }

        public void DeleteProduct(int productId)
        {
            var productDelete = northwindContext.Products.Find(productId);

            northwindContext.Products.Remove(productDelete);
            northwindContext.SaveChanges();
        }
    }
}
