using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class ShipperRepository : IShipperRepository
    {
        private readonly NorthwindContext northwindContext;

        public ShipperRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Shipper> GetAllShippers()
        {
            return northwindContext.Shippers.ToList();
        }

        public void NewShipper(Shipper shipper)
        {
            var newShipper = new Shipper()
            {
                CompanyName = shipper.CompanyName,
                Phone = shipper.Phone
            };
            northwindContext.Shippers.Add(newShipper);
            northwindContext.SaveChanges();
        }

        public void EditShipper(Shipper shipperUpdate)
        {
            var shipper = northwindContext.Shippers.Find(shipperUpdate.ShipperId);
            shipper.CompanyName = shipperUpdate.CompanyName;
            shipper.Phone = shipperUpdate.Phone;
            northwindContext.SaveChanges();
        }

        public void DeleteShipper(int shipperId)
        {
            var shipperDelete = northwindContext.Shippers.Find(shipperId);
            northwindContext.Shippers.Remove(shipperDelete);
            northwindContext.SaveChanges();
        }
    }
}
