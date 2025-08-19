using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly NorthwindContext northwindContext;

        public CategoryRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Category> GetAllcategories()
        {
            return northwindContext.Categories.ToList();

        }

        public void NewCategory( Category category)
        {
            var Ncategory = new Category()
            {
                CategoryName = category.CategoryName,
                Description = category.Description,
                Picture = category.Picture
            };
            northwindContext.Categories.Add(Ncategory);
            northwindContext.SaveChanges();
        }

        public void EditCategory(Category categoryUpdate)
        {
                var category = northwindContext.Categories.Find(categoryUpdate.CategoryId);
                category.CategoryName = categoryUpdate.CategoryName;
                category.Description = categoryUpdate.Description;
                category.Picture = categoryUpdate.Picture;

                northwindContext.SaveChanges();
           
        }


        public void DeleteCategory(int Id)
        {
            var categoryDelete = northwindContext.Categories.Find(Id);
            northwindContext.Categories.Remove(categoryDelete);
            northwindContext.SaveChanges();
        }
    }
}
