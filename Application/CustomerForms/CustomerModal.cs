using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateCustomer;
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

namespace Northwind.CustomerForms
{
    public partial class CustomerModal : Form
    {

        private readonly ICustomerRepository customerRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateCustomerServices createCustomerServices;
        private Customer? editingCustomer;
        public CustomerModal(ICustomerRepository customerRepository, NorthwindContext northwindContext,ICreateCustomerServices createCustomerServices)
        {
            InitializeComponent();
            this.customerRepository = customerRepository;
            this.northwindContext = northwindContext;
            this.createCustomerServices = createCustomerServices;
            FormClosing += CustomerModal_FormClosing;
        }

        private void CustomerModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            CustomerId.Text = "";
            Companynametxt.Text = "";
            contactnametxt.Text = "";
            contactitletxt.Text = "";
            addresstxt.Text = "";
            citytxt.Text = "";
            regiontxt.Text = "";
            postalcodetxt.Text = "";
            countrytxt.Text = "";
            phonetxt.Text = "";
            faxtxt.Text = "";
            editingCustomer = null;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (editingCustomer == null)
                {
                    var request = new CreateCustomerRequest
                    {
                        CustomerId = CustomerId.Text,
                        CompanyName = Companynametxt.Text,
                        ContactName = contactnametxt.Text,
                        ContactTitle = contactitletxt.Text,
                        Address = addresstxt.Text,
                        City = citytxt.Text,
                        Region = regiontxt.Text,
                        PostalCode = postalcodetxt.Text,
                        Country = countrytxt.Text,
                        Phone = phonetxt.Text,
                        Fax = faxtxt.Text
                    };

                    createCustomerServices.CreateCustomer(request);
                }
                else
                {
                    var customerUpdate = northwindContext.Customers.Find(editingCustomer.CustomerId);
                    customerUpdate.CompanyName = Companynametxt.Text;
                    customerUpdate.ContactName = contactnametxt.Text;
                    customerUpdate.ContactTitle = contactitletxt.Text;
                    customerUpdate.Address = addresstxt.Text;
                    customerUpdate.City = citytxt.Text;
                    customerUpdate.Region = regiontxt.Text;
                    customerUpdate.PostalCode = postalcodetxt.Text;
                    customerUpdate.Country = countrytxt.Text;
                    customerUpdate.Phone = phonetxt.Text;
                    customerUpdate.Fax = faxtxt.Text;

                    customerRepository.EditCustomer(customerUpdate);
                }

                DialogResult = DialogResult.OK;
            }
            catch (ValidationException ex)
            {
                var messages = string.Join("\n", ex.Errors.Select(a => a.ErrorMessage));
                MessageBox.Show(messages, "Validation Messages", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }



            DialogResult = DialogResult.OK;
        }

        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        public void Init(Customer? customer)
        {
            editingCustomer = customer;
            
            CustomerId.Text = customer.CustomerId;
            Companynametxt.Text = customer.CompanyName;
            contactnametxt.Text = customer.ContactName;
            contactitletxt.Text = customer.ContactTitle;
            addresstxt.Text = customer.Address;
            citytxt.Text = customer.City;
            regiontxt.Text = customer.Region;
            postalcodetxt.Text = customer.PostalCode;
            countrytxt.Text = customer.Country;
            phonetxt.Text = customer.Phone;
            faxtxt.Text = customer.Fax;
        }
    }
}

