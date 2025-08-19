using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface ITerritoryRepository
    {
        IEnumerable<Territory> GetAllTerritories();
        void NewTerritory(Territory territory);
        void EditTerritory(Territory territoryUpdate);
        void DeleteTerritory(string territoryId);
    }
}
