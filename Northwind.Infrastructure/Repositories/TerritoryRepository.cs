using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class TerritoryRepository : ITerritoryRepository
    {
        private readonly NorthwindContext northwindContext;

        public TerritoryRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Territory> GetAllTerritories()
        {
            return northwindContext.Territories.ToList();
        }

        public void NewTerritory(Territory territory)
        {
            var newTerritory = new Territory()
            {
                TerritoryId = territory.TerritoryId,
                TerritoryDescription = territory.TerritoryDescription,
                RegionId = territory.RegionId
            };
            northwindContext.Territories.Add(newTerritory);
            northwindContext.SaveChanges();
        }

        public void EditTerritory(Territory territoryUpdate)
        {
            var territory = northwindContext.Territories.Find(territoryUpdate.TerritoryId);
            territory.TerritoryDescription = territoryUpdate.TerritoryDescription;
            territory.RegionId = territoryUpdate.RegionId;
            northwindContext.SaveChanges();
        }

        public void DeleteTerritory(string territoryId)
        {
            var territoryDelete = northwindContext.Territories.Find(territoryId);
            northwindContext.Territories.Remove(territoryDelete);
            northwindContext.SaveChanges();
        }
    }
}
