using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NorthwindContext northwindContext;

        public RegionRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Region> GetAllRegions()
        {
            return northwindContext.Regions.ToList();
        }

        public void NewRegion(Region region)
        {
            var newRegion = new Region()
            {
                RegionId = region.RegionId,
                RegionDescription = region.RegionDescription
            };
            northwindContext.Regions.Add(newRegion);
            northwindContext.SaveChanges();
        }

        public void EditRegion(Region regionUpdate)
        {
            var region = northwindContext.Regions.Find(regionUpdate.RegionId);
            region.RegionDescription = regionUpdate.RegionDescription;
            northwindContext.SaveChanges();
        }

        public void DeleteRegion(int regionId)
        {
            var regionDelete = northwindContext.Regions.Find(regionId);
            northwindContext.Regions.Remove(regionDelete);
            northwindContext.SaveChanges();
        }
    }
}
