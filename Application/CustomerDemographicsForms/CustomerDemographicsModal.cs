using FluentValidation;
using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind.CustomerDemographicsForms
{
    public partial class CustomerDemographicsModal : Form
    {
        private CustomerDemographic? CustomerDemographicediting;
        private readonly ICustomerDemographicsRepository customerDemographicRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateCustomerDemographicsService createCustomerDemographicsService;

        public CustomerDemographicsModal(ICustomerDemographicsRepository customerDemographicRepository , NorthwindContext northwindContext , ICreateCustomerDemographicsService createCustomerDemographicsService)
        {
            InitializeComponent();
            this.customerDemographicRepository = customerDemographicRepository;
            this.northwindContext = northwindContext;
            this.createCustomerDemographicsService = createCustomerDemographicsService;
            FormClosing += CustomerDemographicsModal_FormClosing;
        }

        private void CustomerDemographicsModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            typeid.Text = "";
            DemographicsDescriptiotxt.Text = "";
            CustomerDemographicediting = null;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try {
                if (CustomerDemographicediting == null)
                {
                    var request = new CreateCustomerDemographicsRequest
                    {
                        CustomerTypeId = typeid.Text,
                        CustomerDesc = DemographicsDescriptiotxt.Text
                    };

                    createCustomerDemographicsService.CreateCustomerDemographics(request);
                }
                else
                {
                    var customerDemographicUpdate = northwindContext.CustomerDemographics.Find(CustomerDemographicediting.CustomerTypeId);
                    customerDemographicUpdate.CustomerDesc = DemographicsDescriptiotxt.Text;

                    customerDemographicRepository.EditCustomerDemographic(customerDemographicUpdate);
                }


                DialogResult = DialogResult.OK;
            }
            catch (ValidationException ex)
            {
                var messages = string.Join("\n", ex.Errors.Select(a => a.ErrorMessage));
                MessageBox.Show(messages, "Validation Messages", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        
        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        internal void init(CustomerDemographic? customerDemographic)
        {
            CustomerDemographicediting = customerDemographic;
            typeid.Text = customerDemographic.CustomerTypeId;
            DemographicsDescriptiotxt.Text = customerDemographic.CustomerDesc;
        }
    }
}
