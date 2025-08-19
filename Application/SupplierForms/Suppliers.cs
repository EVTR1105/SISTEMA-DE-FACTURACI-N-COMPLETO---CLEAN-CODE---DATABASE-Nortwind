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

namespace Northwind.SupplierForms
{
    public partial class Suppliers : UserControl
    {
        private readonly SupplierModal supplierModal;
        private readonly ISupplierRepository supplierRepository;

        public Suppliers( SupplierModal supplierModal , ISupplierRepository supplierRepository)
        {
            InitializeComponent();
            this.supplierModal = supplierModal;
            this.supplierRepository = supplierRepository;
            Load += Suppliers_Load;
        }

        private void Suppliers_Load(object? sender, EventArgs e)
        {
            loadSupplier();
        }

        private void loadSupplier()
        {
            dataGridView1.DataSource = supplierRepository.GetAllSuppliers();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (supplierModal.ShowDialog() == DialogResult.OK)
            {
                loadSupplier();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un Suplidor!!");
                return;
            }
            else
            {
                var supplier = (Supplier)dataGridView1.SelectedRows[0].DataBoundItem;
                supplierModal.init(supplier);
                if (supplierModal.ShowDialog() == DialogResult.OK)
                {
                    loadSupplier();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un Suplidor!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar Suplidor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var Supplier = (Supplier)dataGridView1.SelectedRows[0].DataBoundItem;
                supplierRepository.DeleteSupplier(Supplier.SupplierId);
                loadSupplier();

            }
        }
    }
}
