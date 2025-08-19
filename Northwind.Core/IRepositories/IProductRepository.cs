using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAllProducts();
        void NewProduct(Product product);
        void EditProduct(Product productUpdate);
        void DeleteProduct(int productId);
    }
}
