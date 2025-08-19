using FluentValidation;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.CreateCategory
{
    public class CreateCategoryServices : ICreateCategoryServices
    {
        private readonly IValidator<CreateCategoryRequest> validator;
        private readonly ICategoryRepository categoryRepository;

        public CreateCategoryServices(IValidator<CreateCategoryRequest> validator, ICategoryRepository categoryRepository)
        {
            this.validator = validator;
            this.categoryRepository = categoryRepository;
        }

        public void CreateCategory(CreateCategoryRequest request)
        {
            validator.ValidateAndThrow(request);
            categoryRepository.NewCategory(new Category
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
                Picture = request.Picture,
            });
        }
    }

}
