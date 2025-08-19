using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
   public interface ISupplierRepository
    {
        IEnumerable<Supplier> GetAllSuppliers();
        void NewSupplier(Supplier supplier);
        void EditSupplier(Supplier supplierUpdate);
        void DeleteSupplier(int supplierId);
    }
}
