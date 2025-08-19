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

namespace Northwind.CustomerDemographicsForms
{
    public partial class CustomerDemographiscs : UserControl
    {
        private readonly CustomerDemographicsModal customerDemographicsModal;
        private readonly ICustomerDemographicsRepository customerDemographicRepository;

        public CustomerDemographiscs( CustomerDemographicsModal customerDemographicsModal,ICustomerDemographicsRepository customerDemographicRepository)
        {
            InitializeComponent();
            Load += CustomerDemographiscs_Load;
            this.customerDemographicsModal = customerDemographicsModal;
            this.customerDemographicRepository = customerDemographicRepository;
        }

        private void CustomerDemographiscs_Load(object? sender, EventArgs e)
        {
            loaddemographics();
        }

        private void loaddemographics()
        {
            dataGridView1.DataSource = customerDemographicRepository.GetAllCustomerDemographics();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (customerDemographicsModal.ShowDialog() == DialogResult.OK)
            {
                loaddemographics();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige una demografia de cliente!!");
                return;
            }
            else
            {
                var customerdemo = (CustomerDemographic)dataGridView1.SelectedRows[0].DataBoundItem;
                customerDemographicsModal.init(customerdemo);
                if (customerDemographicsModal.ShowDialog() == DialogResult.OK)
                {
                    loaddemographics();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige una demografia de cliente!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar demografia de cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var customerdemo = (CustomerDemographic)dataGridView1.SelectedRows[0].DataBoundItem;
                customerDemographicRepository.DeleteCustomerDemographic(customerdemo.CustomerTypeId);
                loaddemographics();

            }
        }
    }
}
