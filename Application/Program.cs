using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Northwind;
using Northwind.Application;
using Northwind.Application.CreateCategory;
using Northwind.Application.CreateCustomer;
using Northwind.Application.CreateEmployee;
using Northwind.Application.CreateProduct;
using Northwind.Application.CreateRegion;
using Northwind.Application.CreateShipper;
using Northwind.Application.CreateSupplier;
using Northwind.Application.CreateTerritory;
using Northwind.CategoryForms;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.CustomerDemographicsForms;
using Northwind.CustomerForms;
using Northwind.EmployeeForms;
using Northwind.Infrastructure;
using Northwind.Infrastructure;
using Northwind.Infrastructure.Repositories;
using Northwind.OrderDetailsForms;
using Northwind.ProductForms;
using Northwind.RegionForms;
using Northwind.ShipperForms;
using Northwind.SupplierForms;
using Northwind.TerritoryForms;
using System.Configuration;

namespace Application
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

            var serviceCollection = new ServiceCollection();

            serviceCollection.AddDbContext<NorthwindContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Connectiondefault"), sqlServerOptions => sqlServerOptions.EnableRetryOnFailure())); ;

            serviceCollection.AddTransient<Menu>();
            serviceCollection.AddTransient<ProductModal>();
            serviceCollection.AddTransient<CategoryModal>();
            serviceCollection.AddTransient<SupplierModal>();
            serviceCollection.AddTransient<ShipperModal>();
            serviceCollection.AddTransient<TerritoryModal>();
            serviceCollection.AddTransient<RegionModal>();
            serviceCollection.AddTransient<CustomerDemographicsModal>();
            serviceCollection.AddTransient<CustomerModal>();
            serviceCollection.AddTransient<EmployeeModal>();
            serviceCollection.AddTransient<OrderdetailModal>();

            serviceCollection.AddTransient<ICategoryRepository, CategoryRepository>();
            serviceCollection.AddTransient<IOrderDetailsRepository, OrderDetailsRepository>();
            serviceCollection.AddTransient<ICustomerDemographicsRepository,CustomerDemographicRepository>();
            serviceCollection.AddTransient<IProductRepository,ProductRepository>();
            serviceCollection.AddTransient<ISupplierRepository,SupplierRepository>();
            serviceCollection.AddTransient<IShipperRepository,ShipperRepository>();
            serviceCollection.AddTransient<ITerritoryRepository,TerritoryRepository>();
            serviceCollection.AddTransient<IOrderRepository,OrderRepository>();
            serviceCollection.AddTransient<IEmployeeRepository,EmployeeRepository>();
            serviceCollection.AddTransient<ICustomerRepository,CustomerRepository>();
            serviceCollection.AddTransient<IRegionRepository,RegionRepository>();

            serviceCollection.AddTransient<ICreateCategoryServices, CreateCategoryServices>();
            serviceCollection.AddTransient<ICreateCustomerServices, CreateCustomerServices>();
            serviceCollection.AddTransient<ICreateCustomerDemographicsService, CreateCustomerDemographicsService>();
            serviceCollection.AddTransient<ICreateSupplierServices, CreateSupplierServices>();
            serviceCollection.AddTransient<ICreateEmployeeServices, CreateEmployeeServices>();
            serviceCollection.AddTransient<ICreateProductServices, CreateProductServices>();
            serviceCollection.AddTransient<ICreateOrderService, CreateOrderService>();
            serviceCollection.AddTransient<ICreateOrderDetailService, CreateOrderDetailService>();
            serviceCollection.AddTransient<ICreateTerritoryServices, CreateTerritoryServices>();
            serviceCollection.AddTransient<ICreateShipperServices, CreateShipperServices>();
            serviceCollection.AddTransient<ICreateRegionServices, CreateRegionServices>();


            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateCategoryRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateCustomerDemographicsRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateSupplierRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateCustomerRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateEmployeeRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateProductRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateOrderRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateOrderDetailRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateTerritoryRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateShipperRequest));
            serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateRegionRequest));


            var serviceProvider = serviceCollection.BuildServiceProvider();


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var form = serviceProvider.GetService<Menu>();
            System.Windows.Forms.Application.Run(form);
        }
    }
}