using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAllcategories();
        
        void NewCategory(Category category);

        void EditCategory(Category categoryUpdate);

        public void DeleteCategory(int Id);
        
    }
}
