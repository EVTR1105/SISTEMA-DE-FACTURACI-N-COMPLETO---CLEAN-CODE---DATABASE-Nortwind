using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateCategory
{
    public class CreateCategoryRequest( )
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public byte[] Picture { get; set; }
    }

}
