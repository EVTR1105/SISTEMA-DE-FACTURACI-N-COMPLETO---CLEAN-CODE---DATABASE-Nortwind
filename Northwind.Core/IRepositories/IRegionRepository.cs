using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface IRegionRepository
    {
        IEnumerable<Region> GetAllRegions();
        void NewRegion(Region region);
        void EditRegion(Region regionUpdate);
        void DeleteRegion(int regionId);
    }
}
