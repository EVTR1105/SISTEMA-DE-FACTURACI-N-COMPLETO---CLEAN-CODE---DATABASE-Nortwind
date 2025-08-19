using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly NorthwindContext northwindContext;

        public SupplierRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Supplier> GetAllSuppliers()
        {
            return northwindContext.Suppliers.ToList();
        }

        public void NewSupplier(Supplier supplier)
        {
            var newSupplier = new Supplier()
            {
                CompanyName = supplier.CompanyName,
                ContactName = supplier.ContactName,
                ContactTitle = supplier.ContactTitle,
                Address = supplier.Address,
                City = supplier.City,
                Region = supplier.Region,
                PostalCode = supplier.PostalCode,
                Country = supplier.Country,
                Phone = supplier.Phone,
                Fax = supplier.Fax,
                HomePage = supplier.HomePage
            };
            northwindContext.Suppliers.Add(newSupplier);
            northwindContext.SaveChanges();
        }

        public void EditSupplier(Supplier supplierUpdate)
        {
            var supplier = northwindContext.Suppliers.Find(supplierUpdate.SupplierId);
            supplier.CompanyName = supplierUpdate.CompanyName;
            supplier.ContactName = supplierUpdate.ContactName;
            supplier.ContactTitle = supplierUpdate.ContactTitle;
            supplier.Address = supplierUpdate.Address;
            supplier.City = supplierUpdate.City;
            supplier.Region = supplierUpdate.Region;
            supplier.PostalCode = supplierUpdate.PostalCode;
            supplier.Country = supplierUpdate.Country;
            supplier.Phone = supplierUpdate.Phone;
            supplier.Fax = supplierUpdate.Fax;
            supplier.HomePage = supplierUpdate.HomePage;
            northwindContext.SaveChanges();
        }

        public void DeleteSupplier(int supplierId)
        {
            var supplierDelete = northwindContext.Suppliers.Find(supplierId);
            northwindContext.Suppliers.Remove(supplierDelete);
            northwindContext.SaveChanges();
        }
    }
}
