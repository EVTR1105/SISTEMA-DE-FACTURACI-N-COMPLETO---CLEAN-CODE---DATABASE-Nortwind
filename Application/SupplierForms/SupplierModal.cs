using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateSupplier;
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

namespace Northwind.SupplierForms
{
    public partial class SupplierModal : Form
    {
        private readonly ISupplierRepository supplierRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateSupplierServices createSupplierServices;
        private Supplier? SupplierExisting;

        public SupplierModal(ISupplierRepository supplierRepository, NorthwindContext northwindContext, ICreateSupplierServices createSupplierServices)
        {
            InitializeComponent();
            this.supplierRepository = supplierRepository;
            this.northwindContext = northwindContext;
            this.createSupplierServices = createSupplierServices;
            FormClosing += SupplierModal_FormClosing;
        }

        private void SupplierModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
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
            homepagetxt.Text = "";
            SupplierExisting = null;
        }

        

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SupplierExisting == null)
                {
                    var request = new CreateSupplierRequest
                    {
                        CompanyName = Companynametxt.Text,
                        ContactName = contactnametxt.Text,
                        ContactTitle = contactitletxt.Text,
                        Address = addresstxt.Text,
                        City = citytxt.Text,
                        Region = regiontxt.Text,
                        PostalCode = postalcodetxt.Text,
                        Country = countrytxt.Text,
                        Phone = phonetxt.Text,
                        Fax = faxtxt.Text,
                        HomePage = homepagetxt.Text
                    };

                    createSupplierServices.CreateSupplier(request);
                }
                else
                {
                    var supplierUpdate = northwindContext.Suppliers.Find(SupplierExisting.SupplierId);
                    supplierUpdate.CompanyName = Companynametxt.Text;
                    supplierUpdate.ContactName = contactnametxt.Text;
                    supplierUpdate.ContactTitle = contactitletxt.Text;
                    supplierUpdate.Address = addresstxt.Text;
                    supplierUpdate.City = citytxt.Text;
                    supplierUpdate.Region = regiontxt.Text;
                    supplierUpdate.PostalCode = postalcodetxt.Text;
                    supplierUpdate.Country = countrytxt.Text;
                    supplierUpdate.Phone = phonetxt.Text;
                    supplierUpdate.Fax = faxtxt.Text;
                    supplierUpdate.HomePage = homepagetxt.Text;

                    supplierRepository.EditSupplier(supplierUpdate);
                }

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
    

    public void init(Supplier? supplier)
        {
            SupplierExisting = supplier;
            Companynametxt.Text = supplier.CompanyName;
            contactnametxt.Text = supplier.ContactName;
            contactitletxt.Text = supplier.ContactTitle;
            addresstxt.Text = supplier.Address;
            citytxt.Text = supplier.City;
            regiontxt.Text = supplier.Region;
            postalcodetxt.Text = supplier.PostalCode;
            countrytxt.Text = supplier.Country;
            phonetxt.Text = supplier.Phone;
            faxtxt.Text = supplier.Fax;
            homepagetxt.Text = supplier.HomePage;

        }

    } }

