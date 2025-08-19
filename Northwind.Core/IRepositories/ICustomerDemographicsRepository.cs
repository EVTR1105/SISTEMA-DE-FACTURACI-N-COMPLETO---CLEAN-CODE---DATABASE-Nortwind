using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface ICustomerDemographicsRepository
    {


        public IEnumerable<CustomerDemographic> GetAllCustomerDemographics();

        public void NewCustomerDemographic(CustomerDemographic customerDemographic);

        public void EditCustomerDemographic(CustomerDemographic customerDemographicUpdate);

        public void DeleteCustomerDemographic(string customerTypeId);
            
        }
    }



