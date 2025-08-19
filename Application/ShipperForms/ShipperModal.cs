using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateShipper;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using System;
using System.Windows.Forms;

namespace Northwind.ShipperForms
{
    public partial class ShipperModal : Form
    {
        private readonly IShipperRepository shipperRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateShipperServices createShipperServices;
        private Shipper editingShipper;

        public ShipperModal(IShipperRepository shipperRepository, NorthwindContext northwindContext,ICreateShipperServices createShipperServices)
        {
            InitializeComponent();

            FormClosing += ShipperModal_FormClosing;
            this.shipperRepository = shipperRepository;
            this.northwindContext = northwindContext;
            this.createShipperServices = createShipperServices;
        }

        private void ShipperModal_FormClosing(object sender, FormClosingEventArgs e)
        {
            companynametxt.Text = "";
            phonetxt.Text = "";
            editingShipper = null;
        }


        public void Init(Shipper shipper)
        {
            editingShipper = shipper;
            companynametxt.Text = shipper.CompanyName;
            phonetxt.Text = shipper.Phone;
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (editingShipper == null)
                {
                    var request = new CreateShipperRequest
                    {
                        CompanyName = companynametxt.Text,
                        Phone = phonetxt.Text
                    };

                    createShipperServices.CreateShipper(request);
                }
                else
                {
                    var shipperUpdate = northwindContext.Shippers.Find(editingShipper.ShipperId);
                    shipperUpdate.CompanyName = companynametxt.Text;
                    shipperUpdate.Phone = phonetxt.Text;

                    shipperRepository.EditShipper(shipperUpdate);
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
    }
}
