using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface IShipperRepository
    {
        IEnumerable<Shipper> GetAllShippers();
        void NewShipper(Shipper shipper);
        void EditShipper(Shipper shipperUpdate);
        void DeleteShipper(int shipperId);
    }
}
