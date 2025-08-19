using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class CustomerDemographicRepository : ICustomerDemographicsRepository
    {
        private readonly NorthwindContext northwindContext;

        public CustomerDemographicRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<CustomerDemographic> GetAllCustomerDemographics()
        {
            return northwindContext.CustomerDemographics.ToList();
        }

        public void NewCustomerDemographic(CustomerDemographic customerDemographic)
        {
            var newCustomerDemographic = new CustomerDemographic()
            {
                CustomerTypeId = customerDemographic.CustomerTypeId,
                CustomerDesc = customerDemographic.CustomerDesc
            };
            northwindContext.CustomerDemographics.Add(newCustomerDemographic);
            northwindContext.SaveChanges();
        }

        public void EditCustomerDemographic(CustomerDemographic customerDemographicUpdate)
        {
            var customerDemographic = northwindContext.CustomerDemographics.Find(customerDemographicUpdate.CustomerTypeId);
            
                customerDemographic.CustomerDesc = customerDemographicUpdate.CustomerDesc;
                northwindContext.SaveChanges();
            
        }

        public void DeleteCustomerDemographic(string customerTypeId)
        {
            var customerDemographicDelete = northwindContext.CustomerDemographics.Find(customerTypeId);
            
                northwindContext.CustomerDemographics.Remove(customerDemographicDelete);
                northwindContext.SaveChanges();
            
        }
    }
}
