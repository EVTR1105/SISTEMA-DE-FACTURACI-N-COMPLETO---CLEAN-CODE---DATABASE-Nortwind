using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;

namespace Northwind.Application.CreateProduct
{
    public class CreateProductServices : ICreateProductServices
    {
        private readonly IValidator<CreateProductRequest> validator;
        private readonly IProductRepository productRepository;

        public CreateProductServices(IValidator<CreateProductRequest> validator, IProductRepository productRepository)
        {
            this.validator = validator;
            this.productRepository = productRepository;
        }

        public void CreateProduct(CreateProductRequest request)
        {
            validator.ValidateAndThrow(request);
            productRepository.NewProduct(new Product
            {
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                UnitsInStock = request.UnitsInStock,
                CategoryId = request.CategoryId,
                SupplierId = request.SupplierId
            });
        }
    }
}
