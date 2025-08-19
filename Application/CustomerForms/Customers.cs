using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using Northwind.ProductForms;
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
    public partial class Customers : UserControl
    {

        private readonly CustomerModal customerModal;
        private readonly ICustomerRepository customerRepository;

        public Customers( CustomerModal customerModal, ICustomerRepository customerRepository)
        {
            InitializeComponent();
            Load += Customers_Load;

            this.customerModal = customerModal;
            this.customerRepository = customerRepository;
        }

        private void Customers_Load(object? sender, EventArgs e)
        {
            loadCustomers();
        }

        private void loadCustomers()
        {
            dataGridView1.DataSource = customerRepository.GetAllCustomers();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (customerModal.ShowDialog() == DialogResult.OK)
            {
                loadCustomers();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un Cliente!!");
                return;
            }
            else
            {
                var customer = (Customer)dataGridView1.SelectedRows[0].DataBoundItem;
                customerModal.Init(customer);
                if (customerModal.ShowDialog() == DialogResult.OK)
                {
                    loadCustomers();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un cliente!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var customer = (Customer)dataGridView1.SelectedRows[0].DataBoundItem;
                customerRepository.DeleteCustomer(customer.CustomerId);
                loadCustomers();

            }
        }
    }
}
